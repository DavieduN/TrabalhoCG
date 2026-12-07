using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class LimitadorDistanciaVR : MonoBehaviour
{
    public NearFarInteractor interactor;
    public float distanciaMinima = 0.8f;
    public float distanciaMaxima = 6f;

    void LateUpdate()
    {
        if (interactor == null || !interactor.hasSelection || interactor.attachTransform == null)
            return;

        Vector3 posLocal = interactor.attachTransform.localPosition;
        posLocal.z = Mathf.Clamp(posLocal.z, distanciaMinima, distanciaMaxima);
        interactor.attachTransform.localPosition = posLocal;
    }
}