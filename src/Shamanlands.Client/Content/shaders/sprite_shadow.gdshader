shader_type spatial;
render_mode skip_vertex_transform, unshaded, cull_disabled, depth_draw_never;

#include "res://shaders/sprite.gdshaderinc"

// Halves the brightness of the terrain as in the original. The value is higher because colors are linear here
const float OPACITY = 0.78;

void fragment() {
	float alpha = sample_pixel(get_pixel(UV)).a;
	if (alpha < 0.25 || alpha > 0.75 || is_beyond_draw_distance(map_position)) {
		discard;
	}

	ALBEDO = vec3(0.0);
	ALPHA = OPACITY;
}
