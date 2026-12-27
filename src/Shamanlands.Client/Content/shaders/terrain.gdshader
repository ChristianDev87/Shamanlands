// Draws land and sea on the same mesh, as in the original. So there can be no gap between them
shader_type spatial;
render_mode world_vertex_coords, unshaded;

#include "res://shaders/color_space.gdshaderinc"
#include "res://shaders/curvature.gdshaderinc"
#include "res://shaders/terrain_color.gdshaderinc"
#include "res://shaders/water_color.gdshaderinc"

// Darkening per cell of distance, measured in six screenshots of the original
const float DISTANCE_FALLOFF = 0.034;

// The area that is drawn with the mouse to select people: first corner, direction of the x axis and size along both axes
uniform vec2 area_start;
uniform vec2 area_right = vec2(1.0, 0.0);
uniform vec2 area_size = vec2(0.0);

// Color and opacity from a picture in the manual of the original
const vec3 AREA_COLOR = vec3(0.84, 0.8, 0.86);
const float AREA_OPACITY = 0.5;

varying vec2 map_position;

void vertex() {
	map_position = VERTEX.xz;
	VERTEX = apply_curvature(VERTEX);
}

bool is_in_area(vec2 position) {
	vec2 offset = position - area_start;
	offset -= round(offset / map_size) * map_size;
	vec2 part = vec2(dot(offset, area_right), dot(offset, vec2(-area_right.y, area_right.x))) / area_size;
	return area_size.x * area_size.y != 0.0 && part == clamp(part, 0.0, 1.0);
}

void fragment() {
	if (is_beyond_draw_distance(map_position)) {
		discard;
	}

	mat2 footprint = mat2(dFdx(map_position), dFdy(map_position));
	float detail = sample_detail(map_position);
	float depth = max(get_relative_depth(VERTEX, VIEW_MATRIX), 0.0);
	float brightness = max(1.0 - DISTANCE_FALLOFF * depth, 0.0);
	vec3 land_color = get_terrain_color(map_position, detail) * srgb_to_linear(vec3(brightness));
	vec3 water_color = get_water_color(map_position, footprint, sample_wave(map_position));
	vec3 color = mix(water_color, land_color, get_land_coverage(map_position, detail));
	if (is_in_area(map_position)) {
		// Blend in sRGB as in the original
		color = srgb_to_linear(mix(pow(color, vec3(1.0 / GAMMA)), AREA_COLOR, AREA_OPACITY));
	}

	ALBEDO = color;
}
