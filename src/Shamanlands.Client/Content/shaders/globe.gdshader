shader_type canvas_item;

#include "res://shaders/terrain_color.gdshaderinc"
#include "res://shaders/water_color.gdshaderinc"

uniform vec3 camera_target;
uniform vec2 screen_size;
// Transition from the map view (0) to the globe view (1)
uniform float transition;

// Relative to the screen height, measured in the original
const float GLOBE_RADIUS = 0.40;
const float ATMOSPHERE_WIDTH = 0.035;
const float START_SCALE = 6.0;

const vec3 SPACE_COLOR = vec3(0.03, 0.05, 0.04);
const vec3 INNER_ATMOSPHERE_COLOR = vec3(0.42, 0.45, 0.95);
const vec3 OUTER_ATMOSPHERE_COLOR = vec3(0.15, 0.17, 0.60);
const vec3 SUN_DIRECTION = vec3(0.35, -0.45, 0.8);
const float AMBIENT_LIGHT = 0.35;
const float DIFFUSE_LIGHT = 0.95;

const float STAR_SIZE = 3.0;
const float STAR_DENSITY = 0.0015;
const float STAR_BRIGHTNESS = 0.4;

float hash(vec2 position) {
	return fract(sin(dot(position, vec2(12.9898, 78.233))) * 43758.5453);
}

vec3 get_surface_color(vec2 position) {
	mat2 footprint = mat2(dFdx(position), dFdy(position));
	float detail = sample_detail(position);
	vec3 water_color = get_water_color(position, footprint, sample_wave(position));
	return mix(water_color, get_terrain_color(position, detail), get_land_coverage(position, detail));
}

void fragment() {
	vec2 offset = (UV - 0.5) * screen_size / screen_size.y;
	float scale = mix(START_SCALE, 1.0, smoothstep(0.0, 1.0, transition));
	float radius = length(offset) / (GLOBE_RADIUS * scale);
	vec3 color = SPACE_COLOR + step(1.0 - STAR_DENSITY, hash(floor(UV * screen_size / STAR_SIZE))) * STAR_BRIGHTNESS;
	if (radius < 1.0) {
		vec2 direction = offset / max(length(offset), 0.00001);
		// The map wraps around the globe once
		vec2 position = camera_target.xz + direction * asin(radius) / TAU * map_size;
		vec3 normal = vec3(direction * radius, sqrt(1.0 - radius * radius));
		float light = AMBIENT_LIGHT + DIFFUSE_LIGHT * max(dot(normal, normalize(SUN_DIRECTION)), 0.0);
		color = get_surface_color(position) * light;
	} else if (radius < 1.0 + ATMOSPHERE_WIDTH) {
		color = mix(INNER_ATMOSPHERE_COLOR, OUTER_ATMOSPHERE_COLOR, (radius - 1.0) / ATMOSPHERE_WIDTH);
	}

	COLOR = vec4(color, smoothstep(0.0, 0.5, transition));
}
