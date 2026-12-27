// The whole world from outside, with north at the top
shader_type canvas_item;

#include "res://shaders/ground_colour.gdshaderinc"

uniform sampler2D heights : filter_linear, repeat_enable;
uniform vec2 middle;
uniform vec2 screen;
uniform float share;

// Measured on the original: a share of the height of the screen
const float RADIUS = 0.40;
const float RIM = 0.035;

float height_at(vec2 place) {
	return texture(heights, (place + 0.5) / map_size).r;
}

void fragment() {
	vec2 way = (UV - 0.5) * screen / screen.y;
	// On the way there the globe comes from close by
	float out_there = length(way) / (RADIUS * mix(6.0, 1.0, smoothstep(0.0, 1.0, share)));
	vec3 colour = vec3(0.03, 0.05, 0.04);
	colour += step(0.9985, fract(sin(dot(floor(UV * screen / 3.0), vec2(12.99, 78.23))) * 43758.5)) * 0.4;
	if (out_there < 1.0 + RIM) {
		colour = mix(vec3(0.42, 0.45, 0.95), vec3(0.15, 0.17, 0.60), (out_there - 1.0) / RIM);
	}
	if (out_there < 1.0) {
		// Once around the globe is once across the map
		float cells = asin(out_there) / TAU * map_size;
		vec2 place = middle + normalize(way + 0.00001) * cells;
		float height = height_at(place);
		vec2 slope = vec2(height_at(place - vec2(1.0, 0.0)) - height_at(place + vec2(1.0, 0.0)),
				height_at(place - vec2(0.0, 1.0)) - height_at(place + vec2(0.0, 1.0)));
		vec3 up = normalize(vec3(slope, 2.0));
		colour = height > 0.0 ? ground_colour(height, up.z, place) * (0.75 + dot(up.xy, vec2(0.5, -0.6)))
							  : mix(vec3(0.10, 0.22, 0.42), vec3(0.14, 0.30, 0.52), grain(place, 0.25));
		vec3 outwards = vec3(way * out_there / max(length(way), 0.00001), sqrt(1.0 - out_there * out_there));
		colour *= 0.35 + 0.95 * max(dot(outwards, normalize(vec3(0.35, -0.45, 0.8))), 0.0);
	}
	COLOR = vec4(colour, smoothstep(0.0, 0.5, share));
}
