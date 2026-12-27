#include "res://shaders/coastline.gdshaderinc"

// Color index by shade (x) and height (y)
uniform sampler2D color_index_table : filter_nearest, repeat_disable;
// Color by color index (x) and slope (y)
uniform sampler2D cliff_color_table : source_color, filter_linear, repeat_disable;
// Shade (r) and slope (g) of each corner
uniform sampler2D shading_map : filter_nearest, repeat_enable;

const vec2 CLIFF_TABLE_SIZE = vec2(128.0, 64.0);
const float HEIGHT_STEPS_PER_CELL = 256.0;

// Fitted to eight screenshots of the original
const float HEIGHT_OFFSET = 150.0;
const float HEIGHT_DETAIL = 70.0;
const float SHADE_DETAIL = 20.0;
// High plateaus all use the same row, measured with a table in which each row had its own color
const float MAX_HEIGHT_ROW = 1020.0;
const float SLOPE_SCALE = 0.25;
// The upper half of the cliff table contains glowing colors, not rock
const float MAX_SLOPE = 31.0;

vec3 lookup_color(ivec2 entry, float slope) {
	float index = min(round(texelFetch(color_index_table, entry, 0).r * 255.0), CLIFF_TABLE_SIZE.x - 1.0);
	return textureLod(cliff_color_table, (vec2(index, slope) + 0.5) / CLIFF_TABLE_SIZE, 0.0).rgb;
}

// Interpolates shade and slope between the cell corners
vec2 sample_shading(vec2 position) {
	ivec2 mask = textureSize(shading_map, 0) - 1;
	ivec2 cell = ivec2(floor(position));
	vec2 t = fract(position);
	vec2 top_left = texelFetch(shading_map, cell & mask, 0).rg;
	vec2 top_right = texelFetch(shading_map, (cell + ivec2(1, 0)) & mask, 0).rg;
	vec2 bottom_left = texelFetch(shading_map, (cell + ivec2(0, 1)) & mask, 0).rg;
	vec2 bottom_right = texelFetch(shading_map, (cell + ivec2(1, 1)) & mask, 0).rg;
	return mix(mix(top_left, top_right, t.x), mix(bottom_left, bottom_right, t.x), t.y) * 255.0;
}

// Returns the terrain color in linear color space
vec3 get_terrain_color(vec2 position, float detail) {
	vec2 shading = sample_shading(position);
	float shade = clamp(shading.x + sample_detail_gradient(position) * SHADE_DETAIL, 0.0, 254.99);
	float slope = min(shading.y * SLOPE_SCALE, MAX_SLOPE);
	float height = sample_height(position) * HEIGHT_STEPS_PER_CELL + HEIGHT_OFFSET;
	height = clamp(min(height, MAX_HEIGHT_ROW) + detail * HEIGHT_DETAIL, 128.0, 1150.0);
	ivec2 entry = ivec2(int(shade), int(height));
	vec2 t = vec2(fract(shade), fract(height));
	vec3 top = mix(lookup_color(entry, slope), lookup_color(entry + ivec2(1, 0), slope), t.x);
	vec3 bottom = mix(lookup_color(entry + ivec2(0, 1), slope), lookup_color(entry + ivec2(1, 1), slope), t.x);
	return mix(top, bottom, t.y);
}
