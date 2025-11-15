using UnityEngine;
using System.Collections;

// 깃 테스트

public class DragBlock : MonoBehaviour
{
    [SerializeField]
    private AnimationCurve curveMovement;

    private float appearTime = 0.5f;

    public void Setup(Vector3 parentPosition){
        StartCoroutine(OnMoveTo(parentPosition, appearTime));
    }

    private IEnumerator OnMoveTo(Vector3 end, float time){
         
        Vector3 start = transform.localPosition;

        float current = 0;
        float percent = 0;

        while (percent < 1)
        {
            current += Time.deltaTime;
            percent = current / time;

// 어떻게 이동? 등속도로 이동하는 것이 아니라 애니메이션 커브를 사용하여 이동하는 것이다. 이걸 왜하냐하면 처음에는 빠르게 이동하고 끝에는 느리게 이동하는 것이 좋기 때문이다.
            transform.position = Vector3.Lerp(start, end, curveMovement.Evaluate(percent));

            yield return null;// 이건 왜하냐하면 다음 프레임을 기다리는 것이다. 
        }   
    }
}
