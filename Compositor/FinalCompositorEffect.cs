using Godot;
using System;
using System.Collections.Generic;

[Tool]
[GlobalClass]
public partial class FinalCompositorEffect : CompositorEffect
{
    public RenderingDevice rd;
    public Rid shader, shaderCopy;
    public Rid pipeline, copyPipeline;
    public Rid depthSampler, normalSampler, colorSampler;
    public Rid colorLookupImageRID;
    [Export] public Texture2D colorLookup;
    
    public void _Init()
    {
        EffectCallbackType = EffectCallbackTypeEnum.PostTransparent;
        rd = RenderingServer.GetRenderingDevice();
        RenderingServer.CallOnRenderThread( Callable.From (_InitializeCompute));
    }

    public FinalCompositorEffect() : base()
    {
        _Init();
    }

    public override void _Notification(int what)
    {
        if(what == NotificationPredelete)
        {
            if( shader.IsValid)
            {
                rd.FreeRid(shader);
            }

            if (shaderCopy.IsValid)
            {
                rd.FreeRid(shaderCopy);
            }
        }
    }

    public void _InitializeCompute()
    {
        rd = RenderingServer.GetRenderingDevice();

        NeedsNormalRoughness = true;

        if(rd == null)
        {
            return;
        }

        var shaderFile = GD.Load<RDShaderFile>("res://Compositor/GLSLTemplate.glsl");
        var shaderSpriv = shaderFile.GetSpirV();

        shader = rd.ShaderCreateFromSpirV(shaderSpriv);

        shaderFile = GD.Load<RDShaderFile>("res://Compositor/GLSLCopy.glsl");
        shaderSpriv = shaderFile.GetSpirV();

        shaderCopy = rd.ShaderCreateFromSpirV(shaderSpriv);

        if (shader.IsValid)
        {
            pipeline = rd.ComputePipelineCreate(shader);
            depthSampler = rd.SamplerCreate(new RDSamplerState());
            normalSampler = rd.SamplerCreate(new RDSamplerState());
            colorSampler = rd.SamplerCreate(new RDSamplerState());
            colorLookupImageRID = rd.SamplerCreate(new RDSamplerState());
            if(PaintingController.instance != null)
                colorLookup = PaintingController.instance.colorLookup;
        }

        if (shaderCopy.IsValid)
        {
            copyPipeline = rd.ComputePipelineCreate(shaderCopy);
        }
    }

    bool setup = false;
    public override void _RenderCallback(int effectCallbackType, RenderData renderData)
    {
        var callbackTypeEnum = (EffectCallbackTypeEnum) effectCallbackType;

        if(setup == false)
        {
            var fmt = new RDTextureFormat();
            fmt.Width = (uint)colorLookup.GetWidth();
            fmt.Height = (uint)colorLookup.GetHeight();
            fmt.Format = RenderingDevice.DataFormat.R8G8B8A8Unorm;
            fmt.UsageBits = RenderingDevice.TextureUsageBits.StorageBit;

            var viewTex = new RDTextureView();

            colorLookupImageRID = rd.TextureCreate(fmt, viewTex, [colorLookup.GetImage().GetData()]);

            setup = true;
        }
        

        if(rd != null && callbackTypeEnum == EffectCallbackTypeEnum.PostTransparent && pipeline.IsValid)
        {
            var renderSceneBuffers = (RenderSceneBuffersRD)renderData.GetRenderSceneBuffers();

            if(renderSceneBuffers != null)
            {
                Vector2I size = renderSceneBuffers.GetInternalSize();
                uint usageBits = (int)RenderingDevice.TextureUsageBits.SamplingBit | (int)RenderingDevice.TextureUsageBits.StorageBit;
                Rid copyTex = renderSceneBuffers.CreateTexture("FinalEffect", "_CopyTexture", RenderingDevice.DataFormat.R8G8B8A8Snorm,usageBits, RenderingDevice.TextureSamples.Samples1, size, 1,0,true,false);

                if(size.X == 0 && size.Y == 0)
                {
                    return;
                }

                var xGroups = (size.X - 1) / 8 + 1;
                var yGroups = (size.Y - 1) / 8 + 1;
                int zGroups = 1;
                Projection inv_proj_mat = renderData.GetRenderSceneData().GetCamProjection().Inverse();
	            Vector4[] inv_proj_mat_array = new Vector4[4]{inv_proj_mat.X, inv_proj_mat.Y, inv_proj_mat.Z, inv_proj_mat.W};
                var pushConstant = new float[] 
                {size.X, size.Y, 0, 0, 
                inv_proj_mat_array[0].X,inv_proj_mat_array[0].Y,inv_proj_mat_array[0].Z,inv_proj_mat_array[0].W,
                inv_proj_mat_array[1].X,inv_proj_mat_array[1].Y,inv_proj_mat_array[1].Z,inv_proj_mat_array[1].W,
                inv_proj_mat_array[2].X,inv_proj_mat_array[2].Y,inv_proj_mat_array[2].Z,inv_proj_mat_array[2].W,
                inv_proj_mat_array[3].X,inv_proj_mat_array[3].Y,inv_proj_mat_array[3].Z,inv_proj_mat_array[3].W,};

                var byteList = new List<byte>();
                Array.ForEach(pushConstant, c => byteList.AddRange( BitConverter.GetBytes( c ) ));

                var pushConstantBytes = byteList.ToArray();

                byteList = new List<byte>();

                pushConstant = new float[] 
                {size.X, size.Y, 0, 0,};

                Array.ForEach(pushConstant, c => byteList.AddRange( BitConverter.GetBytes( c ) ));

                var copyConstantBytes = byteList.ToArray();

                int viewCount = (int) renderSceneBuffers.GetViewCount();

                //colorLookupImage = colorLookup.GetImage(shaderCopy,;

                for(int i = 0; i < viewCount; i++)
                {
                    uint view = (uint) i;

                    Rid inputImage = renderSceneBuffers.GetColorLayer(view);

                    Rid copyTexImage = renderSceneBuffers.GetTextureSlice("FinalEffect", "_CopyTexture", view, 0, 1, 1);

                    var colorUniform = new RDUniform();
                    colorUniform.UniformType = RenderingDevice.UniformType.Image;
                    colorUniform.Binding = 0;
                    colorUniform.AddId(inputImage);

                    var copyUniform = new RDUniform();
                    copyUniform.UniformType = RenderingDevice.UniformType.Image;
                    copyUniform.Binding = 1;
                    copyUniform.AddId(copyTexImage);

                    var uniformSet = UniformSetCacheRD.GetCache(shaderCopy, 0, new Godot.Collections.Array<RDUniform>(){colorUniform, copyUniform});

                    var computeList = rd.ComputeListBegin();
                    rd.ComputeListBindComputePipeline(computeList, copyPipeline);
                    rd.ComputeListBindUniformSet(computeList, uniformSet, 0);
                    rd.ComputeListSetPushConstant(computeList, copyConstantBytes, (uint)copyConstantBytes.Length);
                    rd.ComputeListDispatch(computeList, (uint)xGroups, (uint)yGroups, (uint)zGroups);
                    rd.ComputeListEnd();

                    rd.FreeRid(uniformSet);

                    var depthUniform = new RDUniform();
                    depthUniform.UniformType = RenderingDevice.UniformType.SamplerWithTexture;
                    depthUniform.Binding = 1;
                    depthUniform.AddId(depthSampler);
                    depthUniform.AddId(renderSceneBuffers.GetDepthLayer(view));

                    var colorTextUniform = new RDUniform();
                    colorTextUniform.UniformType = RenderingDevice.UniformType.SamplerWithTexture;
                    colorTextUniform.Binding = 4;
                    colorTextUniform.AddId(colorSampler);
                    colorTextUniform.AddId(copyTexImage);

                    var normalUniform = new RDUniform();
                    normalUniform.UniformType = RenderingDevice.UniformType.SamplerWithTexture;
                    normalUniform.Binding = 2;
                    normalUniform.AddId(normalSampler);
                    normalUniform.AddId(renderSceneBuffers.GetTexture("forward_clustered", "normal_roughness"));
                    

                    var lookupUniform = new RDUniform();
                    lookupUniform.UniformType = RenderingDevice.UniformType.Image;
                    lookupUniform.Binding = 3;
                    lookupUniform.AddId(colorLookupImageRID);

                    uniformSet = UniformSetCacheRD.GetCache(shader, 0, new Godot.Collections.Array<RDUniform>(){colorUniform, depthUniform, normalUniform, lookupUniform, colorTextUniform});

                    computeList = rd.ComputeListBegin();
                    rd.ComputeListBindComputePipeline(computeList, pipeline);
                    rd.ComputeListBindUniformSet(computeList, uniformSet, 0);
                    rd.ComputeListSetPushConstant(computeList, pushConstantBytes, (uint)pushConstantBytes.Length);
                    rd.ComputeListDispatch(computeList, (uint)xGroups, (uint)yGroups, (uint)zGroups);
                    rd.ComputeListEnd();

                    rd.FreeRid(uniformSet);
                }
            }

            
        }
    }


}
