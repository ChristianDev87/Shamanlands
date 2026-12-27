shader_type spatial;
render_mode skip_vertex_transform, unshaded, cull_disabled;

// Small arrow above a selected person. Measured in the original: always 7 x 6 pixels on a screen with 480 lines

#include "res://shaders/curvature.gdshaderinc"
#include "res://shaders/sprite_animation.gdshaderinc"
#include "res://shaders/color_space.gdshaderinc"

// Width and height of each image of the atlas in pixels
uniform sampler2D image_sizes : filter_nearest;

const float SCREEN_LINES = 480.0;
const vec2 SIZE = vec2(7.0, 6.0);
const vec3 ARROW_COLOR = vec3(1.0, 0.843, 0.373);

// First pixel and number of pixels of each row
const ivec2 ROWS[6] = {ivec2(2, 3), ivec2(2, 3), ivec2(0, 7), ivec2(1, 5), ivec2(2, 3), ivec2(3, 1)};

// In front of the head
const float DEPTH_OFFSET = 0.04;

varying vec2 map_position;

void vertex() {
	float is_mirrored;
	ivec2 cell = get_atlas_cell(INSTANCE_CUSTOM, MODEL_MATRIX[2].xyz, VIEW_MATRIX, is_mirrored);
	float height = round(texelFetch(image_sizes, cell, 0).g * 255.0);
	map_position = MODEL_MATRIX[3].xz;

	vec3 origin = (VIEW_MATRIX * vec4(apply_curvature(MODEL_MATRIX[3].xyz), 1.0)).xyz;
	vec3 tip = origin + get_up_direction(VIEW_MATRIX) * (height - SIZE.y) * IMAGE_SIZE / IMAGE_PIXELS;
	tip *= 1.0 - DEPTH_OFFSET / max(length(tip), 1.0);
	VERTEX = tip;

	// Align with the pixels of the screen to get straight edges. The y axis points down here
	vec4 clip_position = PROJECTION_MATRIX * vec4(tip, 1.0);
	vec2 screen_position = (clip_position.xy / clip_position.w * 0.5 + 0.5) * VIEWPORT_SIZE;
	vec2 corner = (UV - vec2(0.5, 1.0)) * SIZE * VIEWPORT_SIZE.y / SCREEN_LINES;
	clip_position.xy = ((floor(screen_position + 0.5) + corner) / VIEWPORT_SIZE * 2.0 - 1.0) * clip_position.w;
	POSITION = clip_position;
}

void fragment() {
	ivec2 pixel = ivec2(clamp(UV, 0.0, 0.9999) * SIZE);
	int column = pixel.x - ROWS[pixel.y].x;
	if (column < 0 || column >= ROWS[pixel.y].y || is_beyond_draw_distance(map_position)) {
		discard;
	}

	ALBEDO = srgb_to_linear(ARROW_COLOR);
}
