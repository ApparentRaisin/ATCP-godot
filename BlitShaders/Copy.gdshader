shader_type texture_blit;

uniform sampler2D source_texture0 : hint_blit_source0, filter_nearest;

void blit() {
	COLOR0 = texture(source_texture0, UV);
}
