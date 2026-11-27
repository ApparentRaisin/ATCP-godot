shader_type texture_blit;
render_mode blend_disabled;

uniform sampler2D _Blit0 : hint_blit_source0;

void blit() {
	COLOR0 = texture(_Blit0, UV);
}
