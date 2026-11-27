shader_type texture_blit;
render_mode blend_disabled;

uniform sampler2D _DepthTexture;
uniform sampler2D _DrawTextureBackBuffer;
uniform sampler2D _Blit0 : hint_blit_source0;
uniform vec2 _ViewportSize;
uniform float _ColorValue;

float hash12(vec2 p)
{
	vec3 p3  = fract(vec3(p.xyx) * .1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

void blit() {
	// Called for each pixel inside the given rect on the DrawableTexture.
	vec4 color = texture(_Blit0, UV);
	vec4 backbuffer = texture(_DrawTextureBackBuffer, FRAGCOORD.xy/_ViewportSize);
	vec4 t = texture(_DepthTexture, FRAGCOORD.xy/_ViewportSize);
	
	float rand = hash12(FRAGCOORD.xy * vec2(34.21,34.21) + vec2(floor(TIME*4.)) * 100.);
	
	float v = color.a > rand ? 1. : 0.;
	//t.b+(1./128.)
	float l = t.b >= backbuffer.a ? t.b + (1./128.) : backbuffer.a;
	COLOR0 = mix(backbuffer, vec4(t.xy,_ColorValue,l), v) ;
}
