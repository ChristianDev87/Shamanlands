#include "res://shaders/coastline.gdshaderinc"

// Color by shade (x) and height (y). The rows below sea level contain the sea colors
uniform sampler2D color_table : source_color, filter_nearest, repeat_disable;
uniform sampler2D wave_texture : filter_linear, repeat_enable;
// Simulation time in ticks
uniform float tick_time = 0.0;

const vec2 COLOR_TABLE_SIZE = vec2(256.0, 1152.0);
const float WAVE_TEXTURE_SIZE = 256.0;
const float WAVE_TEXELS_PER_CELL = 16.0;
const vec2 SECOND_WAVE_OFFSET = vec2(77.0, 17.0);

// Fitted to 24 screenshots of the original
const float BASE_SHADE = 130.0;
const float SHADE_PER_WAVE_HEIGHT = -0.2;
const float MEAN_WAVE_HEIGHT = 230.0;
const float BASE_ROW = 75.0;
const float ROW_DETAIL = 47.0;

const vec2 SAMPLE_OFFSETS[4] = {vec2(-0.125, -0.375), vec2(0.375, -0.125), vec2(0.125, 0.375), vec2(-0.375, 0.125)};

// Sums two wave layers that scroll in opposite directions by one texel per tick
float sample_wave_at_corner(vec2 corner) {
	vec2 texel = vec2(corner.x, -corner.y) * WAVE_TEXELS_PER_CELL + 0.5;
	float first = textureLod(wave_texture, (texel + tick_time) / WAVE_TEXTURE_SIZE, 0.0).r;
	float second = textureLod(wave_texture, (texel + SECOND_WAVE_OFFSET - tick_time) / WAVE_TEXTURE_SIZE, 0.0).r;
	return (first + second) * 255.0;
}

// Returns the wave height from 0 to 510, interpolated between the cell corners as in the original
float sample_wave(vec2 position) {
	vec2 cell = floor(position);
	vec2 t = fract(position);
	float top = mix(sample_wave_at_corner(cell), sample_wave_at_corner(cell + vec2(1.0, 0.0)), t.x);
	float bottom = mix(sample_wave_at_corner(cell + vec2(0.0, 1.0)), sample_wave_at_corner(cell + 1.0), t.x);
	return mix(top, bottom, t.y);
}

// Returns the water color in linear color space. The table is not filtered, its hard steps draw the fine lines on the
// water. The average of four samples per pixel keeps them from flickering.
// The footprint contains the change of the position per pixel to the right and downwards
vec3 get_water_color(vec2 position, mat2 footprint, float wave_height) {
	float shade = clamp(BASE_SHADE + SHADE_PER_WAVE_HEIGHT * (wave_height - MEAN_WAVE_HEIGHT), 0.0, 254.0);
	vec3 color = vec3(0.0);
	for (int i = 0; i < SAMPLE_OFFSETS.length(); i++) {
		float detail = sample_detail_in(position + footprint * SAMPLE_OFFSETS[i], footprint * 0.5);
		float row = clamp(BASE_ROW + detail * ROW_DETAIL, 0.0, 127.0);
		color += textureLod(color_table, (floor(vec2(shade, row)) + 0.5) / COLOR_TABLE_SIZE, 0.0).rgb;
	}

	return color / float(SAMPLE_OFFSETS.length());
}
