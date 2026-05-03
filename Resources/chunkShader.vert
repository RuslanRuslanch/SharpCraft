#version 330

layout(location = 0) in vec3 v_position;
layout(location = 1) in vec2 v_uv;
layout(location = 2) in vec3 v_normal;

uniform mat4 u_view_projection;
uniform mat4 u_model;

out vec2 f_uv;
out vec3 f_normal;

void main()
{
	gl_Position = u_view_projection * u_model * vec4(v_position, 1.0);

	f_normal = v_normal;
	f_uv = v_uv;
}