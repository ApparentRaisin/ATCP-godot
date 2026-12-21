#[compute]
#version 450

// Invocations in the (x, y, z) dimension
layout(local_size_x = 8, local_size_y = 8, local_size_z = 1) in;

layout(rgba16f, set = 0, binding = 0) uniform image2D color_image;

layout(set = 0, binding = 1) uniform sampler2D depth_texture;

layout(set = 0, binding = 2) uniform sampler2D normal_roughness_texture;

layout(rgba8, set = 0, binding = 3) uniform image2D lookup_color;

layout(set = 0, binding = 4) uniform sampler2D color_texture;

// Our push constant
layout(push_constant, std430) uniform Params {
	vec2 raster_size;
	vec2 reserved;
	mat4 inv_proj_matix;
} params;

vec4 get_normal_roughness(vec2 uv) {
	vec4 normal_roughness = texture(normal_roughness_texture, uv);
	float roughness = normal_roughness.w;
	if (roughness > 0.5)
		roughness = 1.0 - roughness;
	roughness /= (127.0 / 255.0);
	return vec4(normalize(normal_roughness.xyz * 2.0 - 1.0), roughness);
}

float get_linear_depth(vec2 uv) {
	float raw_depth = texture(depth_texture, uv).r;
	vec3 ndc = vec3(uv * 2.0 - 1.0, raw_depth);
	vec4 view = params.inv_proj_matix * vec4(ndc, 1.0);
	view.xyz /= view.w;
	return -view.z;
}

vec4 get_color(float value){
	
	float v = floor(value * 255.);
	ivec2 lookupUV = ivec2(vec2(mod(v,16.), floor(v / 15.)) * 32. + 16.);
	return imageLoad(lookup_color, lookupUV);
}

// The code we want to execute in each invocation
void main() {
	ivec2 uv = ivec2(gl_GlobalInvocationID.xy);

	ivec2 size = ivec2(params.raster_size);
	//vec2 required otherwise truncated to ivec2 ie. (0,0)
	//uv = ivec2(floor(clamp(vec2(uv)*4, vec2(0,0), vec2(size))));
	vec2 uv_normalized = vec2(uv) / size;
	vec2 texel = vec2(1.,1.)/vec2(size);

	// Prevent reading/writing out of bounds.
	if (uv.x >= size.x || uv.y >= size.y) {
		return;
	}

	if(uv_normalized.x >= 1){
		return;
	}

	const float _Step = 0.5;
	float depth = 0.;
	vec4 normal = vec4(0.);
	float colorOutline = 0.;


	for(float x = 0; x <= 1; x++)
	{
		for(float y = 0; y <= 1; y++)
		{
			depth += abs(get_linear_depth(uv_normalized + vec2(x - 0.5,y - 0.5) * texel) - get_linear_depth(uv_normalized + vec2(-x + 0.5,-y + 0.5) * texel));
			normal += abs(get_normal_roughness(uv_normalized + vec2(x - 0.5,y - 0.5) * texel) - get_normal_roughness(uv_normalized + vec2(-x + 0.5,-y + 0.5) * texel));
			colorOutline += abs(texture(color_texture, uv_normalized + vec2(x - 0.5,y - 0.5) * texel).z - texture(color_texture, uv_normalized + vec2(-x + 0.5,-y + 0.5) * texel).z);
		}
	}
	//outline
	//float depth = get_linear_depth(uv_normalized + vec2(_Step,0.) * texel) - get_linear_depth(uv_normalized + vec2(-_Step,0.) * texel);
	//depth += get_linear_depth(uv_normalized + vec2(0.,_Step) * texel) - get_linear_depth(uv_normalized + vec2(0.,-_Step) * texel);
	
	//vec4 normal = get_normal_roughness(uv_normalized + vec2(_Step,0.) * texel) - get_normal_roughness(uv_normalized + vec2(-_Step,0.) * texel);
	//normal += get_normal_roughness(uv_normalized + vec2(0.,_Step) * texel) - get_normal_roughness(uv_normalized + vec2(0.,-_Step) * texel);
	
	normal = pow(normal, vec4(3,3,3,3));

	vec3 cS = vec3(uv_normalized*2.-1.,1);
	vec4 p = cS.xyzz;
    vec3 ray = (params.inv_proj_matix * p.xyzz).xyz;
	ray.xy *= -1;
    ray.z = 1;

	float diff = dot(ray,get_normal_roughness(uv_normalized).xyz);
	
	

	//colorOutline = abs(texture(color_texture, uv_normalized + vec2(_Step,0.) * texel).z - texture(color_texture, uv_normalized + vec2(-_Step,0.) * texel).z);
	//colorOutline += abs(texture(color_texture, uv_normalized + vec2(0., _Step) * texel).z - texture(color_texture, uv_normalized + vec2(0.,-_Step) * texel).z);
	colorOutline = colorOutline != 0.0 ? 1. : 0.;

	float outline = colorOutline + (length(abs(normal)) + abs(depth) * diff);
	//outline += colorOutline;
	vec4 outlineVec = vec4((outline) > 0.6 ? 1. : 0. );
	//outlineVec.w = 1;
	// Read from our color buffer.

	vec4 color = imageLoad(color_image, uv);
	vec4 final = get_color(color.x);
	
	
	
	ivec2 uv2 = ivec2(uv / 2);
	if (uv2.x >= size.x || uv2.y >= size.y) {
		return;
	}

	vec4 testingScale = texture(color_texture, uv_normalized);
	
	imageStore(color_image, (uv), final - outlineVec);
}
