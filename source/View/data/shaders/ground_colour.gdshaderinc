#include "res://shaders/grain.gdshaderinc"

// The colours are only for looking at maps, those of the original come with its files
vec3 ground_colour(float height, float flatness, vec2 place) {
	float rough = grain(place, 2.0) * 0.6 + grain(place, 6.0) * 0.4;
	float level = height + (rough - 0.5) * 0.35;
	vec3 colour = mix(vec3(0.62, 0.55, 0.36), vec3(0.27, 0.39, 0.15), smoothstep(0.05, 0.3, level));
	colour = mix(colour, vec3(0.39, 0.42, 0.20), smoothstep(0.8, 1.9, level));
	colour = mix(colour, vec3(0.47, 0.41, 0.33), smoothstep(2.0, 2.7, level));
	colour = mix(vec3(0.36, 0.30, 0.24), colour, smoothstep(0.55, 0.82, flatness));
	return colour * (0.72 + rough * 0.42);
}
