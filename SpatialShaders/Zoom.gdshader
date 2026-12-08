shader_type canvas_item;

uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_nearest;

uniform float _Zoom;
uniform vec2 _Position;

uniform vec2 _MousePosition;
uniform sampler2D _BrushTexture;
uniform float _BrushSize;
uniform float _Painting;
void vertex() {
	// Called for every vertex the material is visible on.
}

void fragment() {
	vec4 color = texture(screen_texture, SCREEN_UV/float(_Zoom) + _Position);
	
	vec2 brushUV = (SCREEN_UV - _MousePosition)  * (540./_BrushSize) * vec2(16./9.,1.) + vec2(0.5,0.5);
	
	float b = texture(_BrushTexture, brushUV).a;
	if(_Painting > 0.5 && b > 0. && brushUV.x > 0. && brushUV.x < 1. && brushUV.y > 0. && brushUV.y < 1.){
		color.rgb = mix(color.rgb, vec3(b), 0.2);
	}
	COLOR = color;
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
