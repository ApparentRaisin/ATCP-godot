shader_type spatial;
render_mode unshaded;

varying vec4 _VertexPosition;
uniform mat4 _CameraData_Transform[8];
uniform mat4 _CameraData_Projection[8];

uniform mat4 _TextureData_Transform[128];
uniform mat4 _TextureData_Projection[128];

uniform float _Time;

uniform sampler2D _CurrentDrawingTexture : filter_nearest;
uniform sampler2DArray _CameraTextureArray : filter_nearest;

uniform int _TexCount;
uniform int _CurrentTextureRefrence;

instance uniform int _AnimatedRefrence;
uniform mat4 _CapturedTransforms[128];

uniform int cull_mask;

void vertex() {
	// Called for every vertex the material is visible on.
	_VertexPosition = (vec4(VERTEX,1));
	//_ScreenPos = _CameraData_Projection[0] * _CameraData_Transform[0] * ;
}

float decode_float(vec2 inp){
	float m = inp.g; //base 8, 1/Math.pow(2,8), 1/256
	float e = floor(inp.r * 255.);
	bool i_sign = false;
	// this is if it was a fraction
	if (e >= 128.) { // if 128-255
	  i_sign = true; // inverse e below
	  e -= 128.;
	}
	// this is if it was a negative number
	if (e >= 64.) { // if 64-127 or 192-255, can't be over 128 thought or above would have changed it
	  m = -m; // inverse m
	  e -= 64.; // subtract 64
	}
	if (i_sign)e = -e; //inverse e if was over 	
	return m * exp2(e);
}

float hash13(vec3 p3)
{
	p3  = fract(p3 * .1031);
	p3 += dot(p3, p3.zyx + 33.33);
	return fract((p3.x + p3.y) * p3.z);
}

float hash12(vec2 p)
{
	vec3 p3  = fract(vec3(p.xyx) * .1031);
	p3 += dot(p3, p3.yzx + 33.33);
	return fract((p3.x + p3.y) * p3.z);
}

void fragment() {
	// Called for every pixel the material is visible on.
	vec4 outColor = vec4(0.05859375,0,0,0); //This is white in the color lookup!
	
	float uvColor = hash12(floor(UV*16.)+0.2);
	
	for(int i = 0; i < _TexCount; i++){
		if(i == _CurrentTextureRefrence){
			vec4 screenPosition = _CameraData_Projection[0] * _CameraData_Transform[0] * (_CapturedTransforms[i] * _VertexPosition);
			vec4 dir = _CameraData_Projection[0] * _CameraData_Transform[0] * (vec4((screenPosition.xy/screenPosition.w),-1,0));
			
			vec2 screenPos = ((screenPosition.xy/screenPosition.w)+vec2(1,1))/2.;
			screenPos.y = 1.0-screenPos.y;
			highp vec4 c = texture(_CurrentDrawingTexture,screenPos.xy);
			c *= screenPos.x > 1. ? 0. : (screenPos.x < 0. ? 0. : 1.);
			c *= screenPos.y > 1. ? 0. : (screenPos.y < 0. ? 0. : 1.);
			c *= (screenPosition.w > 0. ? 1. : 0.);
			
			vec4 p = vec4(screenPos,1,1);
			vec3 ray = (inverse(_CameraData_Projection[0]) * p).xyz;
			ray.xy *= -1.;
			ray.z = 1.;
			
			float vDot = (_CameraData_Projection[0] * _CameraData_Transform[0] * (INV_VIEW_MATRIX * vec4(NORMAL, 0.0))).z < 0. ? 1. : 0.;
			
			highp float depth = decode_float(c.xy);
			highp float linear_depth = 1. / ((depth * (1./0.05 - 1./4000.)) + (1./4000.));
			float depthV = linear_depth - screenPosition.z  > 0. ? 1. : 0.;
			outColor = mix(outColor, vec4(c.z, c.w, 0, 1), (c.w > outColor.g ? 1. : 0.) * depthV * vDot);
		}
		else
		{
			vec4 screenPosition = _TextureData_Projection[i] * _TextureData_Transform[i] * (_CapturedTransforms[i] * _VertexPosition);
			vec2 screenPos = ((screenPosition.xy/screenPosition.w)+vec2(1,1))/2.;
			screenPos.y = 1.0-screenPos.y;
			highp vec4 currentTex = texture(_CameraTextureArray,vec3(screenPos.xy, float(i)));
			currentTex *= screenPos.x > 1. ? 0. : (screenPos.x < 0. ? 0. : 1.);
			currentTex *= screenPos.y > 1. ? 0. : (screenPos.y < 0. ? 0. : 1.);
			currentTex *= (screenPosition.w > 0. ? 1. : 0.);
			highp float depth = decode_float(currentTex.xy);
			highp float linear_depth = 1. / ((depth * (1./0.05 - 1./4000.)) + (1./4000.));
			float depthV = linear_depth - screenPosition.z > 0. ? 1. : 0.;
			
			float vDot = (_TextureData_Projection[i] * _TextureData_Transform[i] * (INV_VIEW_MATRIX * vec4(NORMAL, 0.0))).z < 0. ? 1. : 0.;
			
			outColor = mix(outColor, vec4(currentTex.z, currentTex.w, 0, 1), (currentTex.w > outColor.g ? 1. : 0.) * depthV * vDot);
		}
	}
	outColor.z = uvColor;
	if((int(CAMERA_VISIBLE_LAYERS) & cull_mask) == cull_mask){
		ALBEDO = vec3((floor(UV.x * 16.) + floor(UV.y * 16.) * 16.)/256.,1.,0);
	}
	else
	{
		ALBEDO = outColor.xyz;
	}
}
