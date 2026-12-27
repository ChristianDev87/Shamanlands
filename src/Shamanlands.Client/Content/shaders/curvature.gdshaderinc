// World curvature, relative to the camera target

uniform vec3 camera_target;
uniform float curvature = 0.0;
// Distance of the horizon in cells
uniform float horizon_distance = 12.5;
uniform float draw_distance = 26.0;

// The original stops drawing the sea at the horizon. Here the surface bends down more steeply behind it instead, which
// gives the same horizon without a visible edge
uniform float slope_behind_horizon = 6.0;

// Distant mountains sink below the horizon before they reach the draw distance
uniform float sink_range = 8.0;
uniform float sink_depth = 8.0;

// Returns the additional drop behind the horizon, which does not exist in the original
float get_drop_behind_horizon(vec2 position) {
	float distance_to_target = distance(position, camera_target.xz);
	float distance_behind_horizon = max(distance_to_target - horizon_distance, 0.0);
	float sink = smoothstep(draw_distance - sink_range, draw_distance, distance_to_target);
	return slope_behind_horizon * distance_behind_horizon * curvature + sink * sink_depth;
}

float get_drop(vec2 position) {
	vec2 offset = position - camera_target.xz;
	return dot(offset, offset) * curvature;
}

vec3 apply_curvature(vec3 position) {
	position.y -= get_drop(position.xz) + get_drop_behind_horizon(position.xz);
	return position;
}

// For objects on the terrain. The drop behind the horizon is the same for the whole object, so it is not distorted
vec3 apply_object_curvature(vec3 position, vec3 object_origin) {
	position.y -= get_drop(position.xz) + get_drop_behind_horizon(object_origin.xz);
	return position;
}

bool is_beyond_draw_distance(vec2 position) {
	return distance(position, camera_target.xz) > draw_distance;
}

// Distance to the camera, minus the distance of the camera target
float get_relative_depth(vec3 view_position, mat4 view_matrix) {
	return length(view_position) - length((view_matrix * vec4(camera_target, 1.0)).xyz);
}
