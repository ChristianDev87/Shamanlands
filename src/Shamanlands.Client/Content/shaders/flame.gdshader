shader_type spatial;
render_mode world_vertex_coords, unshaded, blend_premul_alpha, depth_draw_never;

#include "res://shaders/curvature.gdshaderinc"

// Frames of the animation side by side
uniform sampler2D flame_texture : source_color, filter_nearest;
uniform int frame_count = 9;
uniform float tick_time = 0.0;

const float HALF_PIXEL = 0.5 / 32.0;

varying vec2 map_position;
varying flat float frame;

void vertex() {
	map_position = VERTEX.xz;
	// Buildings start with different frames
	frame = mod(floor(tick_time) + floor(MODEL_MATRIX[3].x + MODEL_MATRIX[3].z), float(frame_count));
	VERTEX = apply_object_curvature(VERTEX, MODEL_MATRIX[3].xyz);
}

void fragment() {
	if (is_beyond_draw_distance(map_position)) {
		discard;
	}

	vec4 color = texture(flame_texture, vec2((frame + clamp(UV.x, HALF_PIXEL, 1.0 - HALF_PIXEL)) / float(frame_count), UV.y));
	ALBEDO = color.rgb;
	ALPHA = color.a;
	PREMUL_ALPHA_FACTOR = 1.0;
}
