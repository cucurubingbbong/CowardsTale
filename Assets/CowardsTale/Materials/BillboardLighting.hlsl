#ifndef COWARDS_TALE_BILLBOARD_LIGHTING
#define COWARDS_TALE_BILLBOARD_LIGHTING

// 월드 XZ의 같은 지점에서는 캐릭터와 바닥에 같은 그늘 적용
float CanopyHash(float2 cell)
{
    float3 p = frac(cell.xyx * float3(0.1031, 0.1030, 0.0973));
    p += dot(p, p.yzx + 33.33);
    return frac((p.x + p.y) * p.z);
}

float SoftNoise(float2 p)
{
    float2 cell = floor(p);
    float2 t = frac(p);
    t = t * t * (3 - 2 * t);
    return lerp(lerp(CanopyHash(cell), CanopyHash(cell + float2(1, 0)), t.x),
                lerp(CanopyHash(cell + float2(0, 1)), CanopyHash(cell + 1), t.x), t.y);
}

float Sunlight(float2 world)
{
    // 나뭇잎 사이로 비치는 빛. 카메라 이동과 무관한 월드 좌표
    float2 p = float2(world.x - 0.64 * world.y, world.y + 0.38 * world.x);
    float2 breeze = float2(sin(_Time.y * 0.38), cos(_Time.y * 0.47)) * 0.08;
    float canopy = SoftNoise(p * float2(0.68, 0.31) + breeze);
    float detail = SoftNoise(p * 1.47 - breeze);
    return 1 - smoothstep(0.30, 0.77, canopy * 0.72 + detail * 0.28);
}

#endif
