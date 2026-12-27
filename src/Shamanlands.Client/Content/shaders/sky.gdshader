shader_type sky;

#include "res://shaders/color_space.gdshaderinc"

// The sky of the original is a flat image. It does not move by itself, only with the camera.
// All constants were fitted to screenshots of the original with a height of 960 pixels

// The original blends the layers in sRGB color space, so the textures are not converted
uniform sampler2D gradient_texture : filter_linear, repeat_disable;
uniform sampler2D lower_clouds_texture : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D upper_clouds_texture : filter_linear_mipmap_anisotropic, repeat_enable;

uniform float aspect_ratio = 1.3333;
// Vertical screen position of the horizon, from 0 (top) to 1 (bottom)
uniform float horizon_position = 0.318;
// Clockwise camera rotation in turns
uniform float heading = 0.0;
// Camera movement to the right (x) and forward (y) in cells
uniform vec2 travel = vec2(0.0);

const float REFERENCE_HEIGHT = 960.0;
const float REFERENCE_ASPECT_RATIO = 1.3333;
const float REFERENCE_HORIZON = 305.0;
const float TEXTURE_SIZE = 512.0;

const vec2 GRADIENT_OFFSET = vec2(489.0, 26.0);
const vec2 GRADIENT_SIZE = vec2(1192.0, 424.0);

const float ARCH_CENTER = 158.0;
const float ARCH_CURVATURE = 0.000239;

const float CLOUD_SCALE = 0.3122;
const vec2 CLOUD_OFFSET = vec2(-46.5, 259.0);
const float CLOUD_COMPRESSION_LINEAR = 0.383;
const float CLOUD_COMPRESSION_QUADRATIC = 0.00045;
const float CLOUD_FADE_START = 34.0;
const float CLOUD_FADE_END = 520.0;
const float CLOUD_OPACITY = 0.915;

const float TEXELS_PER_TURN = 853.3;
const vec2 LOWER_CLOUDS_PARALLAX = vec2(2.73, 1.1);
const vec2 UPPER_CLOUDS_PARALLAX = vec2(3.75, 1.8);

vec3 blend_clouds(vec3 color, sampler2D clouds_texture, vec2 texel, float opacity) {
	vec4 clouds = texture(clouds_texture, texel / TEXTURE_SIZE);
	return mix(color, clouds.rgb, clouds.a * opacity);
}

void sky() {
	if (AT_CUBEMAP_PASS) {
		COLOR = vec3(0.0);
	} else {
		// Position in reference pixels, relative to the screen center (x) and to the top of the screen (y).
		// The sky is stretched vertically between the top of the screen and the horizon
		float x = (SCREEN_UV.x - 0.5) * aspect_ratio * REFERENCE_HEIGHT;
		float y = SCREEN_UV.y / max(horizon_position, 0.01) * REFERENCE_HORIZON;

		// The gradient always spans the whole screen
		float gradient_x = x * REFERENCE_ASPECT_RATIO / aspect_ratio;
		vec3 color = texture(gradient_texture, (vec2(gradient_x, y) + GRADIENT_OFFSET) / GRADIENT_SIZE).rgb;

		// The rows of the clouds are curved and become denser towards the horizon
		float row = y - ARCH_CURVATURE * (x - ARCH_CENTER) * (x - ARCH_CENTER);
		float compressed_row = row * (CLOUD_COMPRESSION_LINEAR + CLOUD_COMPRESSION_QUADRATIC * row);
		vec2 texel = vec2(x * CLOUD_SCALE + heading * TEXELS_PER_TURN, compressed_row) + CLOUD_OFFSET;
		float opacity = clamp((CLOUD_FADE_END - row) / (CLOUD_FADE_END - CLOUD_FADE_START), 0.0, 1.0) * CLOUD_OPACITY;
		color = blend_clouds(color, lower_clouds_texture, texel + travel * LOWER_CLOUDS_PARALLAX, opacity);
		color = blend_clouds(color, upper_clouds_texture, texel + travel * UPPER_CLOUDS_PARALLAX, opacity);
		COLOR = srgb_to_linear(color);
	}
}
