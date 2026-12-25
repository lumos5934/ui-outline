# UI Outline

UI Outline는 UI `Image`의 스프라이트 형태를 따라 외곽선을 렌더링하는 컴포넌트입니다. 원본 `Image`를 복제한 오브젝트들을 내부에 생성하고, 스텐실 버퍼로 원본 영역을 제외한 바깥쪽에만 외곽선을 그립니다.


<br>
<br>



## Usage

<img width="257" height="129" alt="image" src="https://github.com/user-attachments/assets/9a5f8d66-eb18-4eac-9086-aa196325dca7" /> <br>
<img width="904" height="134" alt="image" src="https://github.com/user-attachments/assets/f5f5c9b1-5911-42e3-93d8-c6c6c54a5a84" />


`Image` 컴포넌트가 있는 오브젝트에 `UI Outline`를 추가하고, 색상과 두께를 설정합니다.

원본 `Image`의 스프라이트, 타입, Fill 설정 등이 변경되면 외곽선에도 자동으로 반영됩니다. 에디터 모드에서도 동작합니다.

외곽선에 사용하는 머티리얼은 `LLib/UIOutline` 셰이더로 자동 생성되므로 직접 할당하지 않아도 됩니다.

런타임에 `AddComponent`로만 사용하는 경우, 빌드에서 셰이더가 누락되지 않도록 `Project Settings > Graphics > Always Included Shaders`에 등록합니다.

<br>
<br>


## API

### UIOutline

**`color`** : 외곽선 색상. <br>
**`directionMode`** : 외곽선 생성 방향. `Dir4`는 상하좌우, `All`은 대각선을 포함한 주변 전체 방향으로 생성합니다. <br>
**`thickness`** : 외곽선 두께(0-8). 스프라이트 픽셀 단위입니다. <br>
**`alphaCutoff`** : 원본 영역을 판정하는 알파 기준값(0.01-1). <br>

<br>

### UIOutlineMesh

`OutlineUI`가 내부에서 자동으로 추가하는 컴포넌트입니다.

**`Set(List<Vector2> offsets)`** : 외곽선 오프셋 목록을 설정합니다. 값이 변경된 경우에만 메시를 갱신합니다. <br>
**`ModifyMesh(VertexHelper vertexHelper)`** : 원본 메시를 각 오프셋만큼 이동해 복제합니다. <br>
