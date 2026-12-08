shader_type spatial;
render_mode unshaded;

uniform sampler2D _Depth : hint_depth_texture, filter_nearest;
uniform sampler2D _Screen : hint_screen_texture, filter_nearest;

void vertex() {
	//POSITION = vec4(VERTEX, 1.0);
}

vec2 encode_float(float v) {
  vec2 c = vec2(0.0, 0.0);
  if (v < 0.0) { // if it's negative
    c[0] += 64.0;
    v = -v;
  }
  float f = 0.0;
  float e = ceil(log2(v)); // largest exponent of 2 that is larger
  float m = v * exp2(-e); // percentage of e
  if (e < 0.0) { // if it's a fraction
    e = -e;
    c[0] += 128.0;
  }
  c[0] += e;
  m *= 255.0;
  f = floor(m);
  c[1] = m;

  c[0] *= 3.921569E-03; // divide by 255
  c[1] *= 3.921569E-03;
  return c; // aka * 1/255
}

vec4 Blur(sampler2D tex, vec2 uv, int steps){
	vec2 pixel_size = 1.0 / vec2(textureSize(tex, 0));
	vec4 col = vec4(0);
	for(int x = -steps; x <= steps; x++){
		for(int y = -steps; y <= steps; y++){
			col += texture(tex, uv + vec2(float(x),float(y)) * pixel_size * 1.5);
		}
	}
	
	col /= ((float(steps) * 2. + 1.) * (float(steps) * 2. + 1.));
	
	return col;
}


float BlurMax(sampler2D tex, vec2 uv, int steps){
	vec2 pixel_size = 1.0 / vec2(textureSize(tex, 0));
	float col = 1.;
	for(int x = -steps; x <= steps; x++){
		for(int y = -steps; y <= steps; y++){
			col = min(col, texture(tex, uv + vec2(float(x),float(y)) * pixel_size * 1.5).r);
		}
	}	
	return col;
}

void fragment() {
	float depth = BlurMax(_Depth, SCREEN_UV, 1);
	vec4 layer = texture(_Screen, SCREEN_UV);
	
	//depth = max(depth, fwidth(depth));
	//depth = 1.0 / (depth * INV_PROJECTION_MATRIX[2].w + INV_PROJECTION_MATRIX[3].w);
	vec3 c = vec3(encode_float(depth), layer.g);
	
	ALBEDO = c.rgb;///vec3(depthT,0,0);
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
