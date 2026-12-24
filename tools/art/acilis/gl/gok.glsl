in vec2 q; uniform vec3 uA,uB; out vec4 cikti; void main(){ cikti=vec4(mix(uB,uA,smoothstep(-0.15,1.0,q.y)),1.0); }
