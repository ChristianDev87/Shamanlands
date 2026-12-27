// The land falls off in the distance, as on a small planet
uniform float bend = 0.0;
// The point the player looks at
uniform vec3 middle;

vec3 bent(vec3 place) {
	vec2 way = place.xz - middle.xz;
	place.y -= dot(way, way) * bend;
	return place;
}
