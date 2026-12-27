uniform float map_size = 256.0;

// Spots by chance, `count` of them side by side in every cell. They repeat with the map: whoever flies across its edge
// comes in on the other side, and there everything has to look the same
float grain(vec2 p, float count) {
	p *= count;
	vec2 spot = floor(p);
	vec2 t = smoothstep(0.0, 1.0, fract(p));
	vec4 seeds = mod(vec4(spot, spot + 1.0), map_size * count);
	vec4 found = fract(sin(vec4(dot(seeds.xy, vec2(12.99, 78.23)), dot(seeds.zy, vec2(12.99, 78.23)),
			dot(seeds.xw, vec2(12.99, 78.23)), dot(seeds.zw, vec2(12.99, 78.23)))) * 43758.5);
	return mix(mix(found.x, found.y, t.x), mix(found.z, found.w, t.x), t.y);
}
