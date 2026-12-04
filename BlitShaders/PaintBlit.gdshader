shader_type texture_blit;
render_mode blend_disabled;

uniform sampler2D _DepthTexture;
uniform sampler2D _DrawTextureBackBuffer : filter_nearest;
uniform sampler2D _Blit0 : hint_blit_source0, filter_nearest;
uniform vec2 _ViewportSize;
uniform float _ColorValue;

float hash12(vec2 p)
{
	vec3 p3  = fract(vec3(p.xyx) * .1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

float Blur(sampler2D tex, vec2 uv, int steps){
	vec2 pixel_size = 1.0 / vec2(textureSize(tex, 0));
	float col = 0.;
	for(int x = -steps; x <= steps; x++){
		for(int y = -steps; y <= steps; y++){
			col = max(col, texture(tex, uv + vec2(float(x),float(y)) * pixel_size * 1.5).a);
		}
	}
	
	//col /= ((float(steps) * 2. + 1.) * (float(steps) * 2. + 1.));
	
	return col;
}

void blit() {
	// Called for each pixel inside the given rect on the DrawableTexture.
	vec4 color = texture(_Blit0, UV);
	float backbufferA = Blur(_DrawTextureBackBuffer, FRAGCOORD.xy/_ViewportSize, 1);
	vec4 backbuffer = texture(_DrawTextureBackBuffer, FRAGCOORD.xy/_ViewportSize);
	vec4 t = texture(_DepthTexture, FRAGCOORD.xy/_ViewportSize);
	
	float rand = hash12(FRAGCOORD.xy * vec2(34.21,34.21) + vec2(floor(TIME*4.)) * 100.);
	
	float v = color.a > rand ? 1. : 0.;
	//t.b+(1./128.)
	float l = t.b >= backbufferA ? t.b + (1./128.) : backbufferA;
	COLOR0 = mix(backbuffer, vec4(t.xy,_ColorValue,l), v) ;
}
