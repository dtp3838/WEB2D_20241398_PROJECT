# 3주차 실습 결과

## 기록표

![기록표](images/20241398_송시우_과제.jpg)

## 스크린샷

![](images/스크린샷1.png)

![](images/스크린샷2.png)

![](images/스크린샷3.png)

![](images/스크린샷4.png)
## 4주차 실습 결과

### 성능 측정 기록

| # | 맵 | 렌더 모드 | 텍스처 | 청크컬링 | DrawCalls | SetPass | Tris | FPS |
|---|---|---|---|---|---:|---:|---:|---:|
| 1 | 80x80 | Chunk | Single | Auto | 3 | 11 | 16.7k | 60.0 |
| 2 | 80x80 | Individual | Single | Auto | 1403 | 17 | 11.3k | 10.0 |
| 3 | 80x80 | Chunk | Mixed | Auto | 5 | 11 | 16.7k | 57.9 |
| 4 | 80x80 | Chunk | Single | Manual | 3 | 11 | 18.8k | 21.6 |
| 5 | 50x50 | SpriteRenderer | Single | - | 1453 | 14 | 10.2k | 20.9 |
| 6 | 80x80 | Chunk | Mixed+Atlas | Auto | 직접 측정값 | 직접 측정값 | 직접 측정값 | 직접 측정값 |

### 추가 분석

Sprite Atlas를 적용하면 여러 텍스처를 하나로 묶어 처리할 수 있어 텍스처 전환이 줄어든다.  
그래서 기존 Mixed 조건보다 Draw Call이 줄고 렌더링 효율이 좋아진다.

### Stats 스크린샷

#### #1 Chunk
![#1](images/%231.png)

#### #2 Individual
![#2](images/%232.png)

#### #6 Mixed + Atlas
![#6](images/%236.png)

## 5주차 실습 결과

### AI 에셋 전·후 성능 측정

![5주차 표](images/5주차%20표.jpg)

### AI 에셋 생성 결과

#### 적 캐릭터
![AI Enemy](images/ai_enemy_slime.png)

#### 플레이어 캐릭터
![AI Player](images/ai_player_knight.png)

### Unity 적용 결과

![5주차 적용 결과](images/스크린샷%202026-10-02%20140757.png)
