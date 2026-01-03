using Engine;
using static Game.GridPanelWidget;

namespace Game
{
    public class NewFppCamera : BasePerspectiveCamera
    {
        public override bool UsesMovementControls => false;

        public override bool IsEntityControlEnabled => true;

        public NewFppCamera(GameWidget gameWidget) : base(gameWidget) { }

        public override void Activate(Camera previousCamera)
        {
            SetupPerspectiveCamera(previousCamera.ViewPosition, previousCamera.ViewDirection, previousCamera.ViewUp);
        }

        public override void Update(float dt)
        {
            var target = GameWidget.Target;
            if (target == null)
                return;

            Matrix matrix = Matrix.CreateFromQuaternion(GameWidget.Target.ComponentCreatureModel.EyeRotation);
            matrix.Translation = GameWidget.Target.ComponentCreatureModel.EyePosition;

            Vector3 cameraPos =
                matrix.Translation
                - matrix.Forward * 1f
                + 0.2f * matrix.Right ; // FPP bem próxima
            

            SetupPerspectiveCamera(
                cameraPos,
                matrix.Forward,
                matrix.Up
            );
        }

    }
}