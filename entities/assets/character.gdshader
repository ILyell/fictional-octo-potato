shader_type canvas_item;

uniform vec4 outline_color : source_color = vec4(1.0, 1.0, 0.2, 1.0);
uniform float thickness = 1.0;
uniform bool enabled = true;

void fragment() {
    vec4 col = texture(TEXTURE, UV);

    if (!enabled) {
        COLOR = col;
    } else {
        float a = col.a;

        // If this pixel is part of the sprite, draw it normally
        if (a > 0.0) {
            COLOR = col;
        } else {
            // Otherwise, look for nearby opaque pixels to draw outline
            vec2 px = TEXTURE_PIXEL_SIZE * thickness;

            float max_a = 0.0;
            max_a = max(max_a, texture(TEXTURE, UV + vec2( px.x, 0.0)).a);
            max_a = max(max_a, texture(TEXTURE, UV + vec2(-px.x, 0.0)).a);
            max_a = max(max_a, texture(TEXTURE, UV + vec2(0.0,  px.y)).a);
            max_a = max(max_a, texture(TEXTURE, UV + vec2(0.0, -px.y)).a);

            max_a = max(max_a, texture(TEXTURE, UV + vec2( px.x,  px.y)).a);
            max_a = max(max_a, texture(TEXTURE, UV + vec2(-px.x,  px.y)).a);
            max_a = max(max_a, texture(TEXTURE, UV + vec2( px.x, -px.y)).a);
            max_a = max(max_a, texture(TEXTURE, UV + vec2(-px.x, -px.y)).a);

            if (max_a > 0.0) {
                COLOR = outline_color;
            } else {
                COLOR = vec4(0.0);
            }
        }
    }
}