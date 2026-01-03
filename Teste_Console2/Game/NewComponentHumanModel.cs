using Engine;
using Engine.Audio;
using Engine.Graphics;
using GameEntitySystem;
using System;
using System.Xml.Linq;
using TemplatesDatabase;

namespace Game
{
    public class NewComponentHumanModel : ComponentHumanModel
    {

        
        public float m_sinalTime; 

        public bool IsWaveActive;

        public bool IsAPRAUDIRActive;

        public bool IsCelebrationActive;

        public bool IsActive;

        public bool IsToPointActive;

        float m_WaveTime;

        

        public Sound m_pantingSound;

        public bool ctz;
        

        public override void Animate()
        {
            if (IsWaveActive)
            {
                AnimateWave();
            }

            if (IsAPRAUDIRActive)
            {
                AnimateAPRAUDIR();
            }
            if (IsCelebrationActive)
            {
                AnimateCelebration();
            }

            if (IsToPointActive)
            {
                AnimateToPoint();
            }


            Vector3 position = m_componentCreature.ComponentBody.Position;
            Vector3 vector = m_componentCreature.ComponentBody.Rotation.ToYawPitchRoll();


            bool flag = false;
            bool skip = false;
            ModsManager.HookAction("OnModelAnimate", delegate (ModLoader loader)
            {
                loader.OnModelAnimate(this, out skip);
                flag |= skip;
                return false;
            });
            if (flag)
            {
                base.Animate();
                return;
            }
            if (m_lieDownFactorModel == 0f)
            {
                ComponentMount componentMount = m_componentRider?.Mount;
                float num = MathF.Sin((float)Math.PI * 2f * MovementAnimationPhase);
                position.Y += Bob;
                vector.X += m_headingOffset;
                float num2 = (float)MathUtils.Remainder(0.75 * m_subsystemGameInfo.TotalElapsedGameTime + (GetHashCode() & 0xFFFF), 10000.0);
                float x = Math.Clamp(
                    MathUtils.Lerp(-0.3f, 0.3f, SimplexNoise.Noise(1.02f * num2 - 100f))
                    + m_componentCreature.ComponentLocomotion.LookAngles.X
                    + 1f * m_componentCreature.ComponentLocomotion.LastTurnOrder.X
                    + m_headingOffset,
                    0f - MathUtils.DegToRad(80f),
                    MathUtils.DegToRad(80f)
                );
                float y = Math.Clamp(
                    MathUtils.Lerp(-0.3f, 0.3f, SimplexNoise.Noise(0.96f * num2 - 200f)) + m_componentCreature.ComponentLocomotion.LookAngles.Y,
                    0f - MathUtils.DegToRad(45f),
                    MathUtils.DegToRad(45f)
                );
                float num3 = 0f;
                float y2 = 0f;
                float x2 = 0f;
                float y3 = 0f;
                float num4 = 0f;
                float num5 = 0f;
                float num6 = 0f;
                float num7 = 0f;
                if (componentMount != null)
                {
                    if (componentMount.Entity.ValuesDictionary.DatabaseObject.Name == "Boat")
                    {
                        position.Y -= 0.2f;
                        vector.X += (float)Math.PI;
                        num4 = 0.4f;
                        num6 = 0.4f;
                        num5 = 0.2f;
                        num7 = -0.2f;
                        num3 = 1.1f;
                        x2 = 1.1f;
                        y2 = 0.2f;
                        y3 = -0.2f;
                    }
                    else
                    {
                        num4 = 0.5f;
                        num6 = 0.5f;
                        num5 = 0.15f;
                        num7 = -0.15f;
                        y2 = 0.55f;
                        y3 = -0.55f;
                    }
                }
                else if (m_componentCreature.ComponentLocomotion.IsCreativeFlyEnabled)
                {
                    float num8 = m_componentCreature.ComponentLocomotion.LastWalkOrder.HasValue
                        ? MathUtils.Min(0.03f * m_componentCreature.ComponentBody.Velocity.XZ.LengthSquared(), 0.5f)
                        : 0f;
                    num3 = -0.1f - num8;
                    x2 = num3;
                    y2 = MathUtils.Lerp(0f, 0.25f, SimplexNoise.Noise(1.07f * num2 + 400f));
                    y3 = 0f - MathUtils.Lerp(0f, 0.25f, SimplexNoise.Noise(0.93f * num2 + 500f));
                }
                else if (MovementAnimationPhase != 0f)
                {
                    num4 = -0.5f * num;
                    num6 = 0.5f * num;
                    num3 = m_walkLegsAngle * num;
                    x2 = 0f - num3;
                }
                float num9 = 0f;
                if (m_componentMiner != null)
                {
                    float num10 = MathF.Sin(MathF.Sqrt(m_componentMiner.PokingPhase) * (float)Math.PI);
                    num9 = m_componentMiner.ActiveBlockValue == 0 ? 1f * num10 : 0.3f + 1f * num10;
                }
                float num11 = m_punchPhase != 0f
                    ? (0f - MathUtils.DegToRad(90f)) * MathF.Sin((float)Math.PI * 2f * MathUtils.Sigmoid(m_punchPhase, 4f))
                    : 0f;
                float num12 = (m_punchCounter & 1) == 0 ? num11 : 0f;
                float num13 = (m_punchCounter & 1) != 0 ? num11 : 0f;
                float num14 = 0f;
                float num15 = 0f;
                float num16 = 0f;
                float num17 = 0f;
                if (m_rowLeft || m_rowRight)
                {
                    float num18 = 0.6f * (float)Math.Sin(6.91150426864624 * m_subsystemTime.GameTime);
                    float num19 = 0.2f + 0.2f * (float)Math.Cos(6.91150426864624 * (m_subsystemTime.GameTime + 0.5));
                    if (m_rowLeft)
                    {
                        num14 = num18;
                        num15 = num19;
                    }
                    if (m_rowRight)
                    {
                        num16 = num18;
                        num17 = 0f - num19;
                    }
                }
                float num20 = 0f;
                float num21 = 0f;
                float num22 = 0f;
                float num23 = 0f;
                if (m_aimHandAngle != 0f)
                {
                    num20 = 1.5f;
                    num21 = -0.7f;
                    num22 = m_aimHandAngle * 1f;
                    num23 = 0f;
                }
                float num24 = !m_componentCreature.ComponentLocomotion.IsCreativeFlyEnabled ? 1 : 4;
                num4 += MathUtils.Lerp(-0.1f, 0.1f, SimplexNoise.Noise(num2)) + num12 + num14 + num20;
                num5 += MathUtils.Lerp(0f, num24 * 0.15f, SimplexNoise.Noise(1.1f * num2 + 100f)) + num15 + num21;
                num6 += num9 + MathUtils.Lerp(-0.1f, 0.1f, SimplexNoise.Noise(0.9f * num2 + 200f)) + num13 + num16 + num22;
                num7 += 0f - MathUtils.Lerp(0f, num24 * 0.15f, SimplexNoise.Noise(1.05f * num2 + 300f)) + num17 + num23;
                float s = MathUtils.Min(12f * m_subsystemTime.GameTimeDelta, 1f);
                m_headAngles += s * (new Vector2(x, y) - m_headAngles);
                m_handAngles1 += s * (new Vector2(num4, num5) - m_handAngles1);
                m_handAngles2 += s * (new Vector2(num6, num7) - m_handAngles2);
                m_legAngles1 += s * (new Vector2(num3, y2) - m_legAngles1);
                m_legAngles2 += s * (new Vector2(x2, y3) - m_legAngles2);
                if (m_componentCreature.ComponentBody.CrouchFactor == 1)
                {
                    m_legAngles1 *= 0.5f;
                    m_legAngles2 *= 0.5f;
                }
                float f = MathUtils.Sigmoid(m_componentCreature.ComponentBody.CrouchFactor, 4f);
                //Vector3 position2 = new(0f, MathUtils.Lerp(0f, 4f, f), MathUtils.Lerp(0f, -3.3f, f));
                Vector3 position3 = new(position.X, position.Y - MathUtils.Lerp(0f, 0.7f, f), position.Z);
                Vector3 position4 = new(0f, MathUtils.Lerp(0f, 7f, f), MathUtils.Lerp(0f, 28f, f));
                Vector3 scale = new(1f, 1f, MathUtils.Lerp(1f, 0.5f, f));
                SetBoneTransform(m_bodyBone.Index, Matrix.CreateRotationY(vector.X) * Matrix.CreateTranslation(position3));
                SetBoneTransform(m_headBone.Index, Matrix.CreateRotationX(m_headAngles.Y) * Matrix.CreateRotationZ(0f - m_headAngles.X));
                SetBoneTransform(m_hand1Bone.Index, Matrix.CreateRotationY(m_handAngles1.Y) * Matrix.CreateRotationX(m_handAngles1.X));
                SetBoneTransform(m_hand2Bone.Index, Matrix.CreateRotationY(m_handAngles2.Y) * Matrix.CreateRotationX(m_handAngles2.X));
                SetBoneTransform(
                    m_leg1Bone.Index,
                    Matrix.CreateRotationY(m_legAngles1.Y)
                    * Matrix.CreateRotationX(m_legAngles1.X)
                    * Matrix.CreateTranslation(position4)
                    * Matrix.CreateScale(scale)
                );
                SetBoneTransform(
                    m_leg2Bone.Index,
                    Matrix.CreateRotationY(m_legAngles2.Y)
                    * Matrix.CreateRotationX(m_legAngles2.X)
                    * Matrix.CreateTranslation(position4)
                    * Matrix.CreateScale(scale)
                );
            }
            else
            {
                float num25 = MathUtils.Max(DeathPhase, m_lieDownFactorModel);
                float num26 = 1f - num25;
                Vector3 position2 = position
                    + num25
                    * 0.5f
                    * m_componentCreature.ComponentBody.BoxSize.Y
                    * Vector3.Normalize(m_componentCreature.ComponentBody.Matrix.Forward * new Vector3(1f, 0f, 1f))
                    + num25 * Vector3.UnitY * m_componentCreature.ComponentBody.BoxSize.Z * 0.1f;
                SetBoneTransform(
                    m_bodyBone.Index,
                    Matrix.CreateFromYawPitchRoll(vector.X, (float)Math.PI / 2f * num25, 0f) * Matrix.CreateTranslation(position2)
                );
                SetBoneTransform(m_headBone.Index, Matrix.Identity);
                SetBoneTransform(
                    m_hand1Bone.Index,
                    Matrix.CreateRotationY(m_handAngles1.Y * num26) * Matrix.CreateRotationX(m_handAngles1.X * num26)
                );
                SetBoneTransform(
                    m_hand2Bone.Index,
                    Matrix.CreateRotationY(m_handAngles2.Y * num26) * Matrix.CreateRotationX(m_handAngles2.X * num26)
                );
                SetBoneTransform(m_leg1Bone.Index, Matrix.CreateRotationY(m_legAngles1.Y * num26) * Matrix.CreateRotationX(m_legAngles1.X * num26));
                SetBoneTransform(m_leg2Bone.Index, Matrix.CreateRotationY(m_legAngles2.Y * num26) * Matrix.CreateRotationX(m_legAngles2.X * num26));
            }
        }

       

        public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
        {
            base.Load(valuesDictionary, idToEntityMap);
           
            m_subsystemTerrain = Project.FindSubsystem<SubsystemTerrain>(true);
            m_subsystemModelsRenderer = Project.FindSubsystem<SubsystemModelsRenderer>(true);
            m_subsystemNoise = Project.FindSubsystem<SubsystemNoise>(true);
            
            m_componentMiner = Entity.FindComponent<ComponentMiner>();
            m_componentRider = Entity.FindComponent<ComponentRider>();
            m_componentSleep = Entity.FindComponent<ComponentSleep>();
            m_componentPlayer = Entity.FindComponent<ComponentPlayer>();
            m_walkAnimationSpeed = valuesDictionary.GetValue<float>("WalkAnimationSpeed");
            m_walkBobHeight = valuesDictionary.GetValue<float>("WalkBobHeight");
            m_walkLegsAngle = valuesDictionary.GetValue<float>("WalkLegsAngle");

            m_subsystemAudio = Project.FindSubsystem<SubsystemAudio>(true);
            m_pantingSound = m_subsystemAudio.CreateSound("Audio/Joao_craft/Hola_joao");
        }
        public void PlayWave()
        {

            IsWaveActive = true;
            m_WaveTime = 0f;

        }

        public void PlayAPRAUDIR()
        {

            IsAPRAUDIRActive = true;
             m_WaveTime = 0f;
            
        }
        public void PlayCelebration()
        {

            IsCelebrationActive = true;
            m_WaveTime = 0f;

        }

        public void PlayToPoint()
        {

            IsToPointActive = true;
            m_WaveTime = 0f;

        }
        public void AnimateWave()
        {
            m_WaveTime += m_subsystemTime.GameTimeDelta;

            float raiseTime = 0.4f;   // tempo para levantar o braço
            float totalTime = 2.5f; 

            // ==============================
            // FASE 1 — LEVANTAR O BRAÇO
            // ==============================
            if (m_WaveTime < raiseTime)
            {
                float t = m_WaveTime / raiseTime;

                // levanta o braço
                m_handAngles2.X = MathUtils.Lerp(
                    m_handAngles2.X,
                    MathUtils.DegToRad(360f),
                    12f * m_subsystemTime.GameTimeDelta
                );



                // NÃO acena ainda
                return;
            }

            // ==============================
            // FASE 2 — ACENAR
            // ==============================
            
            float waveTime = m_WaveTime - raiseTime;

            float speed = 6f;
            float amplitude = MathUtils.DegToRad(30f);

            float wave = MathUtils.Sin(waveTime * speed) * amplitude;

            m_handAngles2.Y = MathUtils.Lerp(
                    m_handAngles2.Y,
                    MathUtils.DegToRad(-90f),
                    12f * m_subsystemTime.GameTimeDelta
                );

            // mantém braço levantado
            m_handAngles2.X = MathUtils.Lerp(
                m_handAngles2.X,
                MathUtils.DegToRad(540f),
                6f * m_subsystemTime.GameTimeDelta
            );

            // agora sim, aceno
            m_handAngles2.Y += wave * wave;

            // leve cabeça
            m_headAngles.Y = MathUtils.Lerp(
                m_headAngles.Y,
                MathUtils.DegToRad(90f),
                3f * m_subsystemTime.GameTimeDelta
            );

            // ==============================
            // FINALIZA
            // ==============================
            if (m_WaveTime > totalTime)
            {
                IsWaveActive = false;
                m_pantingSound.Stop();
            }
        }

        public void AnimateAPRAUDIR()
        {
            m_WaveTime += m_subsystemTime.GameTimeDelta;

            float raiseTime = 0.4f;
            float totalTime = 5f;

            // ==============================
            // FASE 1 — LEVANTAR OS BRAÇOS
            // ==============================
            if (m_WaveTime < raiseTime)
            {
                m_handAngles1.X = MathUtils.Lerp(
                    m_handAngles1.X,
                    MathUtils.DegToRad(160f),
                    10f * m_subsystemTime.GameTimeDelta
                );

                m_handAngles2.X = MathUtils.Lerp(
                    m_handAngles2.X,
                    MathUtils.DegToRad(160f),
                    10f * m_subsystemTime.GameTimeDelta
                );

                return;
            }

            // ==============================
            // FASE 2 — APLAUDIR
            // ==============================
            float waveTime = m_WaveTime - raiseTime;

            float speed = 12f;
            float amplitude = MathUtils.DegToRad(12f);

            float wave = MathUtils.Sin(waveTime * speed) * amplitude;

            m_handAngles1.Y = MathUtils.Lerp(
                m_handAngles1.Y,
                MathUtils.DegToRad(-15.5f),
                8f * m_subsystemTime.GameTimeDelta
            ) + wave;

            m_handAngles1.X = MathUtils.Lerp(
                    m_handAngles1.X,
                    MathUtils.DegToRad(160f),
                    10f * m_subsystemTime.GameTimeDelta
                );

            m_handAngles2.Y = MathUtils.Lerp(
                m_handAngles2.Y,
                MathUtils.DegToRad(15.5f),
                8f * m_subsystemTime.GameTimeDelta
            ) - wave;

            m_handAngles2.X = MathUtils.Lerp(
                   m_handAngles2.X,
                   MathUtils.DegToRad(160f),
                   10f * m_subsystemTime.GameTimeDelta
               );

            // cabeça leve
            m_headAngles.Y = MathUtils.Lerp(
                m_headAngles.Y,
                MathUtils.DegToRad(25f),
                3f * m_subsystemTime.GameTimeDelta
            );

            if (m_WaveTime > totalTime)
            {
                IsAPRAUDIRActive = false;
                m_WaveTime = 0f;
            }
        }

        public void AnimateCelebration()
        {
            m_WaveTime += m_subsystemTime.GameTimeDelta;

            float raiseTime = 0.4f;
            float totalTime = 2.5f;

            // ==============================
            // FASE 1 — LEVANTAR OS 2 BRAÇO 
            // ==============================
            if (m_WaveTime < raiseTime)
            {

                m_handAngles1.X = MathUtils.Lerp(
                    m_handAngles1.X,
                    MathUtils.DegToRad(500f),
                    10f * m_subsystemTime.GameTimeDelta
                );

                m_handAngles2.X = MathUtils.Lerp(
                    m_handAngles2.X,
                    MathUtils.DegToRad(500f),
                    10f * m_subsystemTime.GameTimeDelta
                );

                return;
            }

            // ==============================
            // FASE 2 — mantem o braço 2 levantado e modifica a posição do PL
            // ==============================
            float PulimTime = m_WaveTime - raiseTime;

            float speed = 12f;
            float amplitude = MathUtils.DegToRad(6f);

            float Apontar = MathUtils.Sin(PulimTime * speed) * amplitude;

            //mantem os braços erguido
            m_handAngles1.X = MathUtils.Lerp(
                   m_handAngles1.X,
                   MathUtils.DegToRad(500f),
                   10f * m_subsystemTime.GameTimeDelta
               ) - Apontar;

            m_handAngles2.X = MathUtils.Lerp(
                   m_handAngles2.X,
                   MathUtils.DegToRad(500f),
                   10f * m_subsystemTime.GameTimeDelta
               ) - Apontar;

            //fim os braços erguido

            

             //corpo pula
             Vector3 pos = m_componentCreature.ComponentBody.Position;
  
            float newY = MathUtils.Lerp(
  
                pos.Y,
  
                pos.Y + 0.3f, // altura do pulo
  
                8f * m_subsystemTime.GameTimeDelta);

            m_componentCreature.ComponentBody.Position =
                new Vector3(pos.X, newY, pos.Z);
            //fim do corpo pula

            // cabeça leve

            m_headAngles.Y = Apontar;

            if (m_WaveTime > totalTime)
            {
                IsCelebrationActive = false;
                m_WaveTime = 0f;
            }
        }

        public void AnimateToPoint()
        {
            m_WaveTime += m_subsystemTime.GameTimeDelta;

            float raiseTime = 0.4f;
            float totalTime = 2.5f;

            // ==============================
            // FASE 1 — LEVANTAR OS BRAÇO 2
            // ==============================
            if (m_WaveTime < raiseTime)
            {


                m_handAngles2.X = MathUtils.Lerp(
                    m_handAngles2.X,
                    MathUtils.DegToRad(250f),
                    10f * m_subsystemTime.GameTimeDelta
                );

                return;
            }

            // ==============================
            // FASE 2 — mantem o braço 2 levantado
            // ==============================
            float ApontarTime = m_WaveTime - raiseTime;

            float speed = 12f;
            float amplitude = MathUtils.DegToRad(12f);

            float Apontar = MathUtils.Sin(ApontarTime * speed) * amplitude;

            m_handAngles2.X = MathUtils.Lerp(
                   m_handAngles2.X,
                   MathUtils.DegToRad(250f),
                   10f * m_subsystemTime.GameTimeDelta
               );

            // cabeça leve

            m_headAngles.Y = Apontar;

            if (m_WaveTime > totalTime)
            {
                IsToPointActive = false;
                m_WaveTime = 0f;
            }
        }

    }
}