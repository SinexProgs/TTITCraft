#version 330

out vec4 outputColor;
uniform float time;

void main()
{
    outputColor = vec4(sin(time) * 0.5 + 0.5, 1.0, 0.0, 1.0);
}