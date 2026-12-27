const float GAMMA = 2.2;

vec3 srgb_to_linear(vec3 color) {
	return pow(color, vec3(GAMMA));
}
