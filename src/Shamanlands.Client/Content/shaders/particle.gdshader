shader_type spatial;
render_mode skip_vertex_transform, unshaded, cull_disabled, depth_draw_never, blend_premul_alpha;

// Draws lights, smoke and dust. INSTANCE_CUSTOM contains the image, its width in cells and the distance by which it is
// moved towards the camera and its opacity

#include "res://shaders/color_space.gdshaderinc"
#include "res://shaders/curvature.gdshaderinc"

// Colors in sRGB with premultiplied alpha
uniform sampler2D atlas : filter_linear;
uniform int columns = 8;
uniform float cell_size = 144.0;

varying vec2 map_position;
varying flat vec2 cell;
varying flat float opacity;

void vertex() {
	int image = int(INSTANCE_CUSTOM.r);
	cell = vec2(float(image % columns), float(image / columns));
	opacity = INSTANCE_CUSTOM.a;
	map_position = MODEL_MATRIX[3].xz;
	vec3 position = (VIEW_MATRIX * vec4(apply_curvature(MODEL_MATRIX[3].xyz), 1.0)).xyz;
	position.xy += VERTEX.xy * INSTANCE_CUSTOM.g;
	VERTEX = position * (1.0 - INSTANCE_CUSTOM.b / max(length(position), 1.0));
}

void fragment() {
	if (is_beyond_draw_distance(map_position)) {
		discard;
	}

	float half_pixel = 0.5 / cell_size;
	vec2 position = cell + clamp(UV, half_pixel, 1.0 - half_pixel);
	vec4 color = texture(atlas, position * cell_size / vec2(textureSize(atlas, 0)));
	color *= opacity;

	// The original blends in sRGB. This linear color has the same result on a black and on a white background
	vec3 on_black = srgb_to_linear(color.rgb);
	vec3 on_white = srgb_to_linear(min(color.rgb + 1.0 - color.a, 1.0));
	ALBEDO = on_black;
	ALPHA = 1.0 - dot(on_white - on_black, vec3(1.0 / 3.0));
	PREMUL_ALPHA_FACTOR = 1.0;
}
