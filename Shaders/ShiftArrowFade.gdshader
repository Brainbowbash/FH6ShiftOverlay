shader_type canvas_item;

varying float position;
uniform float fade_sharpness;
uniform float shift_amount;
uniform float opacity_threshold;
uniform float lower_opacity;

// UV disabled for Polygon2D with no texture. Empty CanvasTexture resource used as workaround

void fragment() {
	
	COLOR.a = min((shift_amount-UV.y)*fade_sharpness,1.) * 
	( max((shift_amount-opacity_threshold)/(1.-opacity_threshold),0.)+lower_opacity ) ;
}
