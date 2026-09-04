// GameManager.SetupStage에 전달되는 순수 데이터. 씬 배치형 SceneInformation을 대체함.
// StageAssembler가 모듈 조립 결과를 집계해 채운 뒤 GameManager로 넘김.
public class StageSetup
{
    public int StageNumber;
    public int MaxItem;
    public int BaseJumpTime;
    public float StarTime;
}
