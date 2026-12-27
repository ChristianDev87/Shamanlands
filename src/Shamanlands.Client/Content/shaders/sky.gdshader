shader_type sky;

#include "res://shaders/color_space.gdshaderinc"

// The clouds of the original are two flat ceilings that turn and move with the camera.
// All constants were fitted to screenshots of the original with a height of 960 pixels

// The original blends the layers in sRGB color space, so the textures are not converted
uniform sampler2D gradient_texture : filter_linear, repeat_disable;
uniform sampler2D lower_clouds_texture : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D upper_clouds_texture : filter_linear_mipmap_anisotropic, repeat_enable;

uniform float aspect_ratio = 1.3333;
// Vertical screen position of the horizon, from 0 (top) to 1 (bottom)
uniform float horizon_position = 0.318;
// Rotation in radians and offset in texels of both cloud layers
uniform float cloud_rotation = 0.0;
uniform vec2 cloud_offset = vec2(0.0);

const float REFERENCE_HEIGHT = 960.0;
const float REFERENCE_ASPECT_RATIO = 1.3333;
const float REFERENCE_HORIZON = 305.0;
const float TEXTURE_SIZE = 512.0;
// Below this line the sky is always hidden by the terrain
const float MAX_Y = 480.0;

const vec2 GRADIENT_OFFSET = vec2(603.0, -9.5);
const vec2 GRADIENT_SIZE = vec2(1230.0, 375.0);

// Scale and vanishing line of each ceiling
const vec2 LOWER_CLOUDS_PERSPECTIVE = vec2(148.5, 586.0);
const vec2 UPPER_CLOUDS_PERSPECTIVE = vec2(193.0, 771.5);
const float FOCAL_LENGTH = 1097.0;

const float CLOUD_OPACITY = 0.965;
const float CLOUD_FADE_HEIGHT = 670.0;

vec3 blend_clouds(vec3 color, sampler2D clouds_texture, vec2 position, vec2 perspective, float opacity) {
	float scale = perspective.x / (perspective.y - position.y);
	vec2 ceiling_position = vec2(position.x, FOCAL_LENGTH) * scale;
	float c = cos(cloud_rotation);
	float s = sin(cloud_rotation);
	vec2 texel = mat2(vec2(c, -s), vec2(s, c)) * ceiling_position + cloud_offset;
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
		float y = min(SCREEN_UV.y / max(horizon_position, 0.01) * REFERENCE_HORIZON, MAX_Y);

		// The gradient always spans the whole screen
		float gradient_x = x * REFERENCE_ASPECT_RATIO / aspect_ratio;
		vec3 color = texture(gradient_texture, (vec2(gradient_x, y) + GRADIENT_OFFSET) / GRADIENT_SIZE).rgb;

		float opacity = CLOUD_OPACITY - y / CLOUD_FADE_HEIGHT;
		color = blend_clouds(color, lower_clouds_texture, vec2(x, y), LOWER_CLOUDS_PERSPECTIVE, opacity);
		color = blend_clouds(color, upper_clouds_texture, vec2(x, y), UPPER_CLOUDS_PERSPECTIVE, opacity);
		COLOR = srgb_to_linear(color);
	}
}
