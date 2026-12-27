shader_type spatial;
render_mode skip_vertex_transform, unshaded, cull_disabled;

#include "res://shaders/sprite.gdshaderinc"

// Shadows have the alpha value 0.5
const float MIN_ALPHA = 0.75;

void fragment() {
	vec2 pixel = get_pixel(UV);
	vec2 width = fwidth(UV * CELL_SIZE);
	vec4 color = sample_pixel(pixel);
	float coverage = step(MIN_ALPHA, color.a);

	// Small images would flicker without the average of several pixels
	if (max(width.x, width.y) > 1.2) {
		color = vec4(0.0);
		coverage = 0.0;
		for (int i = 0; i < 9; i++) {
			vec4 neighbor = sample_pixel(pixel + (vec2(float(i % 3), float(i / 3)) - 1.0) * width / 3.0);
			float weight = step(MIN_ALPHA, neighbor.a) / 9.0;
			color.rgb += neighbor.rgb * weight;
			coverage += weight;
		}

		color.rgb /= max(coverage, 0.001);
	}

	if (coverage < 0.5 || is_beyond_draw_distance(map_position)) {
		discard;
	}

	ALBEDO = color.rgb;
}
