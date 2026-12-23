using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
#endif

namespace CityAdventure.Editor
{
    public static class AnimationControllerFactory
    {
        public static RuntimeAnimatorController CreatePlayerAnimatorController(string animFolder)
        {
            if (!Directory.Exists(animFolder))
            {
                Directory.CreateDirectory(animFolder);
            }

            string controllerPath = Path.Combine(animFolder, "Player_AnimatorController.controller").Replace('\\', '/');
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

            // Parameters
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IsRunning", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Win", AnimatorControllerParameterType.Trigger);

            // Create Animation Clips with real visible motion curves
            AnimationClip idleClip = CreateIdleClip(animFolder);
            AnimationClip walkClip = CreateWalkClip(animFolder);
            AnimationClip runClip = CreateRunClip(animFolder);
            AnimationClip jumpClip = CreateJumpClip(animFolder);
            AnimationClip dieClip = CreateDeathClip(animFolder);
            AnimationClip winClip = CreateVictoryClip(animFolder);

            // States
            AnimatorStateMachine sm = controller.layers[0].stateMachine;

            AnimatorState stateIdle = sm.AddState("Idle");
            stateIdle.motion = idleClip;

            AnimatorState stateWalk = sm.AddState("Walk");
            stateWalk.motion = walkClip;

            AnimatorState stateRun = sm.AddState("Run");
            stateRun.motion = runClip;

            AnimatorState stateJump = sm.AddState("Jump");
            stateJump.motion = jumpClip;

            AnimatorState stateDie = sm.AddState("Death");
            stateDie.motion = dieClip;

            AnimatorState stateWin = sm.AddState("Victory");
            stateWin.motion = winClip;

            sm.defaultState = stateIdle;

            // Idle -> Walk
            AnimatorStateTransition idleToWalk = stateIdle.AddTransition(stateWalk);
            idleToWalk.hasExitTime = false;
            idleToWalk.duration = 0.15f;
            idleToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            idleToWalk.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsRunning");

            // Idle -> Run
            AnimatorStateTransition idleToRun = stateIdle.AddTransition(stateRun);
            idleToRun.hasExitTime = false;
            idleToRun.duration = 0.15f;
            idleToRun.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            idleToRun.AddCondition(AnimatorConditionMode.If, 0f, "IsRunning");

            // Walk -> Idle
            AnimatorStateTransition walkToIdle = stateWalk.AddTransition(stateIdle);
            walkToIdle.hasExitTime = false;
            walkToIdle.duration = 0.15f;
            walkToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");

            // Walk -> Run
            AnimatorStateTransition walkToRun = stateWalk.AddTransition(stateRun);
            walkToRun.hasExitTime = false;
            walkToRun.duration = 0.15f;
            walkToRun.AddCondition(AnimatorConditionMode.If, 0f, "IsRunning");

            // Run -> Walk
            AnimatorStateTransition runToWalk = stateRun.AddTransition(stateWalk);
            runToWalk.hasExitTime = false;
            runToWalk.duration = 0.15f;
            runToWalk.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsRunning");
            runToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");

            // Run -> Idle
            AnimatorStateTransition runToIdle = stateRun.AddTransition(stateIdle);
            runToIdle.hasExitTime = false;
            runToIdle.duration = 0.15f;
            runToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");

            // Any -> Jump
            AnimatorStateTransition anyToJump = sm.AddAnyStateTransition(stateJump);
            anyToJump.hasExitTime = false;
            anyToJump.duration = 0.1f;
            anyToJump.AddCondition(AnimatorConditionMode.If, 0f, "Jump");

            // Jump -> Idle
            AnimatorStateTransition jumpToIdle = stateJump.AddTransition(stateIdle);
            jumpToIdle.hasExitTime = false;
            jumpToIdle.duration = 0.2f;
            jumpToIdle.AddCondition(AnimatorConditionMode.If, 0f, "IsGrounded");

            // Any -> Die
            AnimatorStateTransition anyToDie = sm.AddAnyStateTransition(stateDie);
            anyToDie.hasExitTime = false;
            anyToDie.duration = 0.1f;
            anyToDie.AddCondition(AnimatorConditionMode.If, 0f, "Die");

            // Any -> Win
            AnimatorStateTransition anyToWin = sm.AddAnyStateTransition(stateWin);
            anyToWin.hasExitTime = false;
            anyToWin.duration = 0.1f;
            anyToWin.AddCondition(AnimatorConditionMode.If, 0f, "Win");

            AssetDatabase.SaveAssets();
            return controller;
        }

        private static AnimationClip CreateIdleClip(string folder)
        {
            AnimationClip clip = new AnimationClip();
            clip.name = "Player_Idle";
            clip.wrapMode = WrapMode.Loop;

            // Breathing expansion curve on chest
            AnimationCurve scaleX = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1.2f, 1.05f), new Keyframe(2.4f, 1f));
            AnimationCurve scaleY = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1.2f, 1.05f), new Keyframe(2.4f, 1f));
            AnimationCurve scaleZ = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1.2f, 1.05f), new Keyframe(2.4f, 1f));

            clip.SetCurve("Model_Root/Pelvis/Spine/Chest", typeof(Transform), "m_LocalScale.x", scaleX);
            clip.SetCurve("Model_Root/Pelvis/Spine/Chest", typeof(Transform), "m_LocalScale.y", scaleY);
            clip.SetCurve("Model_Root/Pelvis/Spine/Chest", typeof(Transform), "m_LocalScale.z", scaleZ);

            // Subtle vertical pelvis breathing bob
            AnimationCurve posY = new AnimationCurve(new Keyframe(0f, 0.92f), new Keyframe(1.2f, 0.94f), new Keyframe(2.4f, 0.92f));
            clip.SetCurve("Model_Root/Pelvis", typeof(Transform), "m_LocalPosition.y", posY);

            string path = Path.Combine(folder, "Player_Idle.anim").Replace('\\', '/');
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static AnimationClip CreateWalkClip(string folder)
        {
            AnimationClip clip = new AnimationClip();
            clip.name = "Player_Walk";
            clip.wrapMode = WrapMode.Loop;

            // 0.8s walk cycle
            AnimationCurve legL = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.2f, 30f), new Keyframe(0.4f, 0f), new Keyframe(0.6f, -30f), new Keyframe(0.8f, 0f));
            AnimationCurve legR = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.2f, -30f), new Keyframe(0.4f, 0f), new Keyframe(0.6f, 30f), new Keyframe(0.8f, 0f));

            clip.SetCurve("Model_Root/Pelvis/LeftUpperLeg", typeof(Transform), "localEulerAnglesRaw.x", legL);
            clip.SetCurve("Model_Root/Pelvis/RightUpperLeg", typeof(Transform), "localEulerAnglesRaw.x", legR);

            string path = Path.Combine(folder, "Player_Walk.anim").Replace('\\', '/');
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static AnimationClip CreateRunClip(string folder)
        {
            AnimationClip clip = new AnimationClip();
            clip.name = "Player_Run";
            clip.wrapMode = WrapMode.Loop;

            // 0.5s run cycle
            AnimationCurve legL = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.125f, 50f), new Keyframe(0.25f, 0f), new Keyframe(0.375f, -50f), new Keyframe(0.5f, 0f));
            AnimationCurve legR = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.125f, -50f), new Keyframe(0.25f, 0f), new Keyframe(0.375f, 50f), new Keyframe(0.5f, 0f));

            clip.SetCurve("Model_Root/Pelvis/LeftUpperLeg", typeof(Transform), "localEulerAnglesRaw.x", legL);
            clip.SetCurve("Model_Root/Pelvis/RightUpperLeg", typeof(Transform), "localEulerAnglesRaw.x", legR);

            string path = Path.Combine(folder, "Player_Run.anim").Replace('\\', '/');
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static AnimationClip CreateJumpClip(string folder)
        {
            AnimationClip clip = new AnimationClip();
            clip.name = "Player_Jump";

            AnimationCurve legL = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.2f, -25f), new Keyframe(0.5f, 0f));
            clip.SetCurve("Model_Root/Pelvis/LeftUpperLeg", typeof(Transform), "localEulerAnglesRaw.x", legL);

            string path = Path.Combine(folder, "Player_Jump.anim").Replace('\\', '/');
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static AnimationClip CreateDeathClip(string folder)
        {
            AnimationClip clip = new AnimationClip();
            clip.name = "Player_Death";

            AnimationCurve spinePitch = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.8f, -75f));
            clip.SetCurve("Model_Root/Pelvis/Spine", typeof(Transform), "localEulerAnglesRaw.x", spinePitch);

            string path = Path.Combine(folder, "Player_Death.anim").Replace('\\', '/');
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        private static AnimationClip CreateVictoryClip(string folder)
        {
            AnimationClip clip = new AnimationClip();
            clip.name = "Player_Victory";
            clip.wrapMode = WrapMode.Loop;

            AnimationCurve armL = new AnimationCurve(new Keyframe(0f, -135f), new Keyframe(0.5f, -155f), new Keyframe(1f, -135f));
            clip.SetCurve("Model_Root/Pelvis/Spine/Chest/LeftUpperArm", typeof(Transform), "localEulerAnglesRaw.x", armL);

            string path = Path.Combine(folder, "Player_Victory.anim").Replace('\\', '/');
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }
    }
}
