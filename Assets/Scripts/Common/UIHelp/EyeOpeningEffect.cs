using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
namespace Common.UI
{
    public class EyeOpeningEffect : MonoBehaviour
    {

        [SerializeField] private Image targetImage;
        [SerializeField] private string propertyName = "_Radius";
        [SerializeField] private float duration = 2f;

        private Material materialInstance;
        private int propertyId;

        private void Start ()
        {
            // 确保Image组件存在
            if (targetImage == null)
                targetImage = GetComponent<Image>();

            // 创建材质的实例以避免修改原始材质
            materialInstance = new Material(targetImage.material);
            targetImage.material = materialInstance;

            // 获取属性ID（更高效）
            propertyId = Shader.PropertyToID(propertyName);

            // 初始化值为0
            materialInstance.SetFloat(propertyId, 0f);

            // 使用DoTween动画
            DOTween.To(
                () => materialInstance.GetFloat(propertyId), // 获取当前值
                x => materialInstance.SetFloat(propertyId, x), // 设置新值
                1f, // 目标值
                duration // 持续时间
            ).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                Destroy(this.gameObject.transform.parent.transform.gameObject);
            }); // 可以添加缓动效果
        }

        private void OnDestroy ()
        {
            // 清理材质实例
            if (materialInstance != null)
                Destroy(materialInstance);
        }
    }

}
