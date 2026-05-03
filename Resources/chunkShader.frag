#version 330

in vec2 f_uv;
in vec3 f_normal;

uniform sampler2D u_texture_unit;

out vec4 out_color;

void main()
{
	vec4 color = texture(u_texture_unit, f_uv);

	if (color.a == 0.0)
	{
		discard;
	}

	out_color = color;
}
