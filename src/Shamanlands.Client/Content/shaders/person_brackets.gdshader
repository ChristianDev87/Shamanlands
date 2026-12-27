shader_type spatial;
render_mode skip_vertex_transform, unshaded, cull_disabled, depth_test_disabled;

// Four corners around the person under the mouse. Sizes and colors were measured in the original

#include "res://shaders/curvature.gdshaderinc"
#include "res://shaders/sprite_animation.gdshaderinc"
#include "res://shaders/color_space.gdshaderinc"

// Width and height of each image of the atlas in pixels
uniform sampler2D image_sizes : filter_nearest;

const float SCREEN_LINES = 480.0;

// Space around the image in its own pixels. One of the lower pixels is below the feet
const vec2 MARGIN = vec2(3.0, 6.0);
const float BELOW_FEET = 1.0;

// In pixels on a screen with 480 lines
const float LINE_LENGTH = 6.0;
const float LINE_WIDTH = 1.5;

const vec3 DARK_COLOR = vec3(0.58, 0.61, 0.61);
const vec3 BRIGHT_COLOR = vec3(0.97, 0.96, 0.94);
const float PULSE_SECONDS = 0.4;

varying vec2 map_position;
varying vec2 offset;
varying flat vec2 half_size;

vec2 get_screen_position(vec4 clip_position) {
	return clip_position.xy / clip_position.w * 0.5;
}

void vertex() {
	float is_mirrored;
	ivec2 cell = get_atlas_cell(INSTANCE_CUSTOM, MODEL_MATRIX[2].xyz, VIEW_MATRIX, is_mirrored);
	map_position = MODEL_MATRIX[3].xz;
	vec2 size = round(texelFetch(image_sizes, cell, 0).rg * 255.0) + MARGIN;

	vec3 feet = (VIEW_MATRIX * vec4(apply_curvature(MODEL_MATRIX[3].xyz), 1.0)).xyz;
	vec3 up = get_up_direction(VIEW_MATRIX) * IMAGE_SIZE / IMAGE_PIXELS;
	vec4 bottom = PROJECTION_MATRIX * vec4(feet - up * BELOW_FEET, 1.0);
	vec4 top = PROJECTION_MATRIX * vec4(feet + up * (size.y - BELOW_FEET), 1.0);
	vec4 side = PROJECTION_MATRIX * vec4(feet + vec3(size.x * IMAGE_SIZE / IMAGE_PIXELS, 0.0, 0.0) - up * BELOW_FEET, 1.0);

	// All sizes in pixels on a screen with 480 lines
	vec2 screen_size = vec2(VIEWPORT_SIZE.x / VIEWPORT_SIZE.y, 1.0) * SCREEN_LINES;
	float width = abs(get_screen_position(side).x - get_screen_position(bottom).x) * screen_size.x;
	float height = abs(get_screen_position(top).y - get_screen_position(bottom).y) * screen_size.y;
	half_size = vec2(width, height) * 0.5;
	offset = (UV - 0.5) * 2.0 * (half_size + LINE_WIDTH);

	vec2 center = (get_screen_position(top) + get_screen_position(bottom)) * 0.5;
	VERTEX = feet;
	POSITION = vec4((center + offset / screen_size) * 2.0 * bottom.w, bottom.z, bottom.w);
}

void fragment() {
	// Distance from the outline, positive towards the center
	vec2 inner = half_size - abs(offset);
	vec2 line = step(abs(inner), vec2(LINE_WIDTH * 0.5));
	vec2 range = step(vec2(-LINE_WIDTH * 0.5), inner) * step(inner, vec2(LINE_LENGTH));
	if (max(line.x * range.y, line.y * range.x) < 0.5 || is_beyond_draw_distance(map_position)) {
		discard;
	}

	ALBEDO = srgb_to_linear(mix(DARK_COLOR, BRIGHT_COLOR, 0.5 + 0.5 * sin(TIME * TAU / PULSE_SECONDS)));
}
