shader_type canvas_item;

uniform vec2 scan_origin;
uniform float scan_radius;
uniform float scan_width = 32.0;
uniform float pulse_outer_width = 6.0;

uniform float grid_size = 16.0;
uniform float grid_strength = 0.4;
uniform float grid_line_width = 0.1;
uniform float grid_lifetime = 1.5;

uniform vec2 tilemap_pos;
uniform vec4 pulse_color : source_color;
uniform vec4 grid_color : source_color;
//uniform float grid_hold_distance = 100.0;

uniform float pulse_fade_distance = 640.0;
uniform float scan_pulse_distance = 640.0;
uniform float scan_fade_distance = 64.0;

uniform float shimmer_speed = 4.0;
uniform float shimmer_strength = 0.35;

uniform float scan_speed;
uniform float scan_elapsed;

varying vec2 world_pos;

void vertex() {
	world_pos = (MODEL_MATRIX * vec4(VERTEX, 0.0, 1.0)).xy;
	// Called for every vertex the material is visible on.
}

void fragment() {
	float dist = distance(world_pos, scan_origin);
	
	float time_hit = dist / scan_speed;
	float time_since_scan = scan_elapsed - time_hit;
	
	// ----- Scan pulse -----
	float pulse_outer = 1.0 - smoothstep(scan_radius, scan_radius + pulse_outer_width, dist);
	float pulse_inner = smoothstep(scan_radius - scan_width, scan_radius, dist);
	float pulse = pulse_outer * pulse_inner;
	//float pulse = 1.0 - smoothstep(0.0, scan_width, abs(dist - scan_radius));
	float pulse_fade = 1.0 - smoothstep(0.0, pulse_fade_distance, scan_radius);
	pulse *= pulse_fade;
	
	// ----- Scanned area -----
	float scanned = step(0.0, time_since_scan);
	float grid_fade = 1.0 - smoothstep(0.0, grid_lifetime, time_since_scan);
	
	float has_been_scanned = step(0.0, time_since_scan);
	float within_scan_range = 1.0 - smoothstep(scan_pulse_distance - scan_fade_distance, scan_pulse_distance, dist);
	
	//float grid_appear = smoothstep(0.0, 1.0, time_since_scan);
	//
	//temporal_grid_fade *= grid_appear;
	grid_fade *= scanned;
	grid_fade *= has_been_scanned;
	grid_fade *= within_scan_range;
	
	// ----- Grid -----
	vec2 grid_uv = world_pos / grid_size;
	float gx = abs(fract(grid_uv.x));
	float gy = abs(fract(grid_uv.y));
	float line_x = step(gx, grid_line_width);
	float line_y = step(gy, grid_line_width);
	//float line_x = step(0.8, fract(grid_uv.x));
	//float line_y = step(0.8, fract(grid_uv.y));
	float grid = max(line_x, line_y);
	
	// ----- Shimmer -----
	float shimmer_a = sin(world_pos.x * 0.12 + world_pos.y * 0.08 + TIME * shimmer_speed);
	float shimmer_b = sin(world_pos.x * -0.05 + world_pos.y * 0.17 + TIME * shimmer_speed * 0.7);
	float shimmer = (shimmer_a + shimmer_b) * 0.25 + 0.5;
	float shimmer_factor = mix(1.0 - shimmer_strength, 1.0 + shimmer_strength, shimmer);
	
	// ----- Base texture -----
	vec4 tex = texture(TEXTURE, UV);
	vec3 result = tex.rgb;
	
	result += pulse_color.rgb * pulse;
	result += grid_color.rgb * grid * grid_fade * grid_strength * shimmer_factor;

	COLOR = vec4(result, tex.a);
}