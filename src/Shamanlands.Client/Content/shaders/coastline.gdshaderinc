// Terrain heights in cells
uniform sampler2D height_map : filter_linear, repeat_enable;
// 1 for cells with at least one corner above the sea, 0 otherwise
uniform sampler2D land_cells : filter_nearest, repeat_enable;
uniform sampler2D detail_texture : filter_linear_mipmap_anisotropic, repeat_enable;
uniform float map_size = 256.0;

const float CELLS_PER_DETAIL_TEXTURE = 8.0;
const float DETAIL_TEXTURE_SIZE = 256.0;

// Fitted to seven coastlines of the original, 95 % of the pixels match
const float COASTLINE_THRESHOLD = 0.24;
const float COASTLINE_SOFTNESS = 0.04;
const float COASTLINE_DETAIL = 0.2;

vec2 get_detail_uv(vec2 position) {
	return vec2(position.x, -position.y) / CELLS_PER_DETAIL_TEXTURE;
}

float sample_height(vec2 position) {
	return textureLod(height_map, (position + 0.5) / map_size, 0.0).r;
}

// Returns the detail value from -1 to 1
float sample_detail(vec2 position) {
	return (texture(detail_texture, get_detail_uv(position)).r * 255.0 - 128.0) / 128.0;
}

// Returns the average detail value of an area. The columns of the footprint are its edges
float sample_detail_in(vec2 position, mat2 footprint) {
	vec2 uv = get_detail_uv(position);
	return (textureGrad(detail_texture, uv, get_detail_uv(footprint[0]), get_detail_uv(footprint[1])).r * 255.0 - 128.0) / 128.0;
}

// Returns the diagonal gradient of the detail texture
float sample_detail_gradient(vec2 position) {
	vec2 uv = get_detail_uv(position);
	return texture(detail_texture, uv + 1.0 / DETAIL_TEXTURE_SIZE).r - texture(detail_texture, uv).r;
}

// Samples the land cells with a quadratic B-spline filter. This rounds the corners of the cells
float sample_land_cells(vec2 position) {
	ivec2 mask = textureSize(land_cells, 0) - 1;
	ivec2 cell = ivec2(floor(position));
	vec2 t = fract(position);
	vec2 weights[3] = {0.5 * (1.0 - t) * (1.0 - t), 0.75 - (t - 0.5) * (t - 0.5), 0.5 * t * t};
	float land = 0.0;
	for (int y = 0; y < 3; y++) {
		for (int x = 0; x < 3; x++) {
			land += texelFetch(land_cells, (cell + ivec2(x, y) - 1) & mask, 0).r * weights[x].x * weights[y].y;
		}
	}

	return land;
}

// Returns 0 for water and 1 for land, with a frayed edge in between
float get_land_coverage(vec2 position, float detail) {
	float land = sample_land_cells(position) + detail * COASTLINE_DETAIL;
	return smoothstep(COASTLINE_THRESHOLD - COASTLINE_SOFTNESS, COASTLINE_THRESHOLD + COASTLINE_SOFTNESS, land);
}
