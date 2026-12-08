shader_type spatial;
//render_mode unshaded;

varying float delta;

instance uniform vec3 _Elbow;
instance uniform vec3 _Hand;
instance uniform float _Factor;
instance uniform float _Offset;
instance uniform float _SetHand;
instance uniform vec3 _Endpoint;

mat4 LookDir(vec3 direction, vec3 tangent, vec3 from){
	direction = normalize(direction);
	//tangent = vec3(1,1,0);
	
	highp vec3 right = cross(tangent, direction);
	highp vec3 up = cross(direction, normalize(right));
	return mat4( vec4(normalize(right),0),  vec4(normalize(up),0), vec4(direction,0), vec4(from,0));
}

vec3 hash33(vec3 p3)
{
	p3 = fract(p3 * vec3(.1031, .1030, .0973));
    p3 += dot(p3, p3.yxz+33.33);
    return fract((p3.xxy + p3.yxx)*p3.zyx);

}

void vertex() {
	highp vec3 dir = normalize(vec3(1,1,1));
	vec3 right = cross(vec3(0,1,0), dir);
	vec3 up = cross(dir, right);
	
	delta = VERTEX.z;
	highp float v =  ((VERTEX.z)*_Factor)-_Offset;
	vec3 lookAtPosition0 = mix(mix(vec3(0,0,0), _Elbow, clamp(v,0.,1.)), mix(_Elbow, _Hand, clamp(v,0.,1.)),clamp(v,0.,1.));
	vec3 lookAtPosition1 = mix(mix(vec3(0,0,0), _Elbow, clamp(v,0.,1.)+0.01), mix(_Elbow, _Hand, clamp(v,0.,1.)+0.01),clamp(v,0.,1.)+0.01);
	
	VERTEX -= vec3(0,0,VERTEX.z);//mix(tooElbow, fromElbow, v);
	vec3 tangent = (vec3(0,1,0));
	vec3 direction = lookAtPosition1-lookAtPosition0;
	if(abs(dot(direction,tangent)) > 0.9){
		tangent = (vec3(0,1,0));
	}
	
	v = clamp(v-1.,0.,1.);
	vec3 final = _SetHand < 0.5? 
	(LookDir(direction,tangent, lookAtPosition0 + normalize(direction) * (delta - _Factor * 3.)) * vec4(VERTEX,1.)).xyz : 
	(LookDir(_Endpoint,tangent, lookAtPosition0 + _Endpoint * (delta - _Factor * 3.) + vec3(0.4,0.4,0.4) * _Endpoint) * vec4(VERTEX,1.)).xyz;
	VERTEX = mix( (LookDir(direction,tangent, lookAtPosition0) * vec4(VERTEX,1.)).xyz, final, clamp(v * 10.,0.,1.));
	//VERTEX = (LookDir(direction,tangent, lookAtPosition0) * vec4(VERTEX,1.)).xyz;
	if(v > 1.){
		
		
		//VERTEX += vec3(0,0,VERTEX.z);
	}else{
		
	}
	// Called for every vertex the material is visible on.
}

void fragment() {
	float v =  pow(delta,0.2)-0.15;
	ALBEDO = vec3(1,1,1);// mix(vec3(1,1,1), vec3(0,0,0), clamp(v,0.,1.));// Called for every pixel the material is visible on.
}

//void light() {
//	// Called for every pixel for every light affecting the material.
//	// Uncomment to replace the default light processing function with this one.
//}
