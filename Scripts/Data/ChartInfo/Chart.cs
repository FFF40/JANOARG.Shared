using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using JANOARG.Shared.Utils.Animation;

namespace JANOARG.Shared.Data.ChartInfo
{
    public interface IDeepClonable<T>
    {
        public T DeepClone();
    }

    [System.Serializable]
    public class Chart : IDeepClonable<Chart>
    {
        public const uint UnassignedZOrder = uint.MaxValue;

        public string DifficultyName  = "Normal";
        public string DifficultyLevel = "6";
        public int    DifficultyIndex = 1;
        public float  ChartConstant   = 6;

        public string CharterName    = "";
        public string AltCharterName = "";

        public List<LaneGroup> Groups = new();
        public List<Lane>      Lanes  = new();

        public CameraController Camera = new();
        public Vector3          CameraPivot;
        public Vector3          CameraRotation;

        public Palette Palette = new();

        public Chart()
        {
        }

        public Chart DeepClone()
        {
            Chart clone = new()
            {
                DifficultyName = DifficultyName,
                DifficultyLevel = DifficultyLevel,
                DifficultyIndex = DifficultyIndex,
                ChartConstant = ChartConstant,
                Camera = Camera.DeepClone(),
                Palette = Palette.DeepClone(),
                CameraPivot = new Vector3(CameraPivot.x, CameraPivot.y, CameraPivot.z),
                CameraRotation = new Vector3(CameraRotation.x, CameraRotation.y, CameraRotation.z),
            };

            foreach (LaneGroup group in Groups)
            {
                LaneGroup groupClone = group.DeepClone();
                groupClone.GroupUuid = 0;
                clone.Groups.Add(groupClone);
            }

            foreach (Lane lane in Lanes)
            {
                Lane laneClone = lane.DeepClone();
                laneClone.GroupUuid = 0;
                clone.Lanes.Add(laneClone);
            }

            return clone;
        }
    }

    [System.Serializable]
    public class CameraController : Storyboardable, IDeepClonable<CameraController>
    {
        public Vector3 CameraPivot;
        public float   PivotDistance = 10;
        public Vector3 CameraRotation;
    
        public override TimestampType[] timestampTypes => ThisTimestampTypes;
        public static TimestampType[] ThisTimestampTypes = 
        {
            #region Camera Pivot
            new()
            {
                ID = TimestampIDs.CameraPivot_X,
                Name = "Camera Pivot X",
                StoryboardGetter = (x) => ((CameraController)x).CameraPivot.x,
                StoryboardSetter = (x, a) => { ((CameraController)x).CameraPivot.x = a; }
            },
            new()
            {
                ID = TimestampIDs.CameraPivot_Y,
                Name = "Camera Pivot Y",
                StoryboardGetter = (x) => ((CameraController)x).CameraPivot.y,
                StoryboardSetter = (x, a) => { ((CameraController)x).CameraPivot.y = a; }
            },
            new()
            {
                ID = TimestampIDs.CameraPivot_Z,
                Name = "Camera Pivot Z",
                StoryboardGetter = (x) => ((CameraController)x).CameraPivot.z,
                StoryboardSetter = (x, a) => { ((CameraController)x).CameraPivot.z = a; }
            },
            #endregion

            new()
            {
                ID = TimestampIDs.PivotDistance,
                Name = "Pivot Distance",
                StoryboardGetter = (x) => ((CameraController)x).PivotDistance,
                StoryboardSetter = (x, a) => { ((CameraController)x).PivotDistance = a; }
            },

            #region Camera Rotation
            new()
            {
                ID = TimestampIDs.CameraRotation_X,
                Name = "Camera Rotation X",
                StoryboardGetter = (x) => ((CameraController)x).CameraRotation.x,
                StoryboardSetter = (x, a) => { ((CameraController)x).CameraRotation.x = a; }
            },
            new()
            {
                ID = TimestampIDs.CameraRotation_Y,
                Name = "Camera Rotation Y",
                StoryboardGetter = (x) => ((CameraController)x).CameraRotation.y,
                StoryboardSetter = (x, a) => { ((CameraController)x).CameraRotation.y = a; }
            },
            new()
            {
                ID = TimestampIDs.CameraRotation_Z,
                Name = "Camera Rotation Z",
                StoryboardGetter = (x) => ((CameraController)x).CameraRotation.z,
                StoryboardSetter = (x, a) => { ((CameraController)x).CameraRotation.z = a; }
            },
            #endregion
        };

        public CameraController DeepClone()
        {
            CameraController clone = new()
            {
                Storyboard = Storyboard.SelfReference(),
                CameraPivot = new Vector3(CameraPivot.x, CameraPivot.y, CameraPivot.z),
                CameraRotation = new Vector3(CameraRotation.x, CameraRotation.y, CameraRotation.z),
                PivotDistance = PivotDistance
            };

            return clone;
        }
    }

// Style 
    [System.Serializable]
    public class Palette : Storyboardable, IDeepClonable<Palette>
    {
        // Reserved default style UUID (index 0 in legacy charts). Never remap on clone.
        public const ulong DefaultStyleUuidConst = 0xA;

        public Color BackgroundColor = Color.black;
        public Color InterfaceColor  = Color.white;

        public List<LaneStyle> LaneStyles = new();
        public List<HitStyle>  HitStyles  = new();

        public override TimestampType[] timestampTypes => ThisTimestampTypes;
        public static TimestampType[] ThisTimestampTypes = 
        {
            #region Background Color (RGB)
            new()
            {
                ID = TimestampIDs.BackgroundColor_R,
                Name = "Background Color R",
                StoryboardGetter = (x) => ((Palette)x).BackgroundColor.r,
                StoryboardSetter = (x, a) => { ((Palette)x).BackgroundColor.r = a; }
            },
            new()
            {
                ID = TimestampIDs.BackgroundColor_G,
                Name = "Background Color G",
                StoryboardGetter = (x) => ((Palette)x).BackgroundColor.g,
                StoryboardSetter = (x, a) => { ((Palette)x).BackgroundColor.g = a; }
            },
            new()
            {
                ID = TimestampIDs.BackgroundColor_B,
                Name = "Background Color B",
                StoryboardGetter = (x) => ((Palette)x).BackgroundColor.b,
                StoryboardSetter = (x, a) => { ((Palette)x).BackgroundColor.b = a; }
            },
            #endregion

            #region Interface Color (RGBA)
            new()
            {
                ID = TimestampIDs.InterfaceColor_R,
                Name = "Interface Color R",
                StoryboardGetter = (x) => ((Palette)x).InterfaceColor.r,
                StoryboardSetter = (x, a) => { ((Palette)x).InterfaceColor.r = a; }
            },
            new()
            {
                ID = TimestampIDs.InterfaceColor_G,
                Name = "Interface Color G",
                StoryboardGetter = (x) => ((Palette)x).InterfaceColor.g,
                StoryboardSetter = (x, a) => { ((Palette)x).InterfaceColor.g = a; }
            },
            new()
            {
                ID = TimestampIDs.InterfaceColor_B,
                Name = "Interface Color B",
                StoryboardGetter = (x) => ((Palette)x).InterfaceColor.b,
                StoryboardSetter = (x, a) => { ((Palette)x).InterfaceColor.b = a; }
            },
            new()
            {
                ID = TimestampIDs.InterfaceColor_A,
                Name = "Interface Color A",
                StoryboardGetter = (x) => ((Palette)x).InterfaceColor.a,
                StoryboardSetter = (x, a) => { ((Palette)x).InterfaceColor.a = a; }
            },
            #endregion
        };

        public Palette DeepClone()
        {
            Palette clone = new()
            {
                BackgroundColor = new Color(BackgroundColor.r, BackgroundColor.g, BackgroundColor.b, BackgroundColor.a),
                InterfaceColor = new Color(InterfaceColor.r, InterfaceColor.g, InterfaceColor.b, InterfaceColor.a),
                Storyboard = Storyboard.SelfReference()
            };

            foreach (LaneStyle ls in LaneStyles) clone.LaneStyles.Add(ls.DeepClone());
            foreach (HitStyle hs in HitStyles) clone.HitStyles.Add(hs.DeepClone());

            return clone;
        }
    }

    [System.Serializable]
    public class LaneStyle : Storyboardable, IDeepClonable<LaneStyle>, IUuidIdentifiableChartObject
    {
        public ulong  UUID { get; set; }
        public string Name;

        public string LaneMaterial    = "Default";
        public string LaneColorTarget = "_Color";
        public Color  LaneColor       = Color.black;

        public string JudgeMaterial    = "Default";
        public string JudgeColorTarget = "_Color";
        public Color  JudgeColor       = Color.black;

        public override TimestampType[] timestampTypes => ThisTimestampTypes;
        public static TimestampType[] ThisTimestampTypes = 
        {
            #region Lane Color
            new()
            {
                ID = TimestampIDs.LaneColor_R,
                Name = "Lane Color R",
                StoryboardGetter = (x) => ((LaneStyle)x).LaneColor.r,
                StoryboardSetter = (x, a) => { ((LaneStyle)x).LaneColor.r = a; }
            },
            new()
            {
                ID = TimestampIDs.LaneColor_G,
                Name = "Lane Color G",
                StoryboardGetter = (x) => ((LaneStyle)x).LaneColor.g,
                StoryboardSetter = (x, a) => { ((LaneStyle)x).LaneColor.g = a; }
            },
            new()
            {
                ID = TimestampIDs.LaneColor_B,
                Name = "Lane Color B",
                StoryboardGetter = (x) => ((LaneStyle)x).LaneColor.b,
                StoryboardSetter = (x, a) => { ((LaneStyle)x).LaneColor.b = a; }
            },
            new()
            {
                ID = TimestampIDs.LaneColor_A,
                Name = "Lane Color A",
                StoryboardGetter = (x) => ((LaneStyle)x).LaneColor.a,
                StoryboardSetter = (x, a) => { ((LaneStyle)x).LaneColor.a = a; }
            },
            #endregion

            #region Judgeline Color
            new()
            {
                ID = TimestampIDs.JudgeColor_R,
                Name = "Judge Color R",
                StoryboardGetter = (x) => ((LaneStyle)x).JudgeColor.r,
                StoryboardSetter = (x, a) => { ((LaneStyle)x).JudgeColor.r = a; }
            },
            new()
            {
                ID = TimestampIDs.JudgeColor_G,
                Name = "Judge Color G",
                StoryboardGetter = (x) => ((LaneStyle)x).JudgeColor.g,
                StoryboardSetter = (x, a) => { ((LaneStyle)x).JudgeColor.g = a; }
            },
            new()
            {
                ID = TimestampIDs.JudgeColor_B,
                Name = "Judge Color B",
                StoryboardGetter = (x) => ((LaneStyle)x).JudgeColor.b,
                StoryboardSetter = (x, a) => { ((LaneStyle)x).JudgeColor.b = a; }
            },
            new()
            {
                ID = TimestampIDs.JudgeColor_A,
                Name = "Judge Color A",
                StoryboardGetter = (x) => ((LaneStyle)x).JudgeColor.a,
                StoryboardSetter = (x, a) => { ((LaneStyle)x).JudgeColor.a = a; }
            },
            #endregion
        };

        public LaneStyle DeepClone()
        {
            LaneStyle clone = new()
            {
                Name = Name,
                LaneMaterial = LaneMaterial,
                LaneColorTarget = LaneColorTarget,
                LaneColor = new Color(LaneColor.r, LaneColor.g, LaneColor.b, LaneColor.a),
                JudgeMaterial = JudgeMaterial,
                JudgeColorTarget = JudgeColorTarget,
                JudgeColor = new Color(JudgeColor.r, JudgeColor.g, JudgeColor.b, JudgeColor.a),
                Storyboard = Storyboard.SelfReference(),
                
                // UUID CANNOT BE CLONED
                UUID = 0
            };

            return clone;
        }
    }

    [System.Serializable]
    public class HitStyle : Storyboardable, IDeepClonable<HitStyle>, IUuidIdentifiableChartObject
    {
        public ulong UUID { get; set; }
        public string Name;

        public string MainMaterial    = "Default";
        public string MainColorTarget = "_Color";
        public Color  NormalColor     = Color.black;
        public Color  CatchColor      = Color.blue;

        public string HoldTailMaterial    = "Default";
        public string HoldTailColorTarget = "_Color";
        public Color  HoldTailColor       = Color.black;

        public override TimestampType[] timestampTypes => ThisTimestampTypes;
        public static TimestampType[] ThisTimestampTypes = {
            #region Tap Note Color
            new()
            {
                ID = TimestampIDs.NormalColor_R,
                Name = "Normal Color R",
                StoryboardGetter = (x) => ((HitStyle)x).NormalColor.r,
                StoryboardSetter = (x, a) => { ((HitStyle)x).NormalColor.r = a; }
            },
            new()
            {
                ID = TimestampIDs.NormalColor_G,
                Name = "Normal Color G",
                StoryboardGetter = (x) => ((HitStyle)x).NormalColor.g,
                StoryboardSetter = (x, a) => { ((HitStyle)x).NormalColor.g = a; }
            },
            new()
            {
                ID = TimestampIDs.NormalColor_B,
                Name = "Normal Color B",
                StoryboardGetter = (x) => ((HitStyle)x).NormalColor.b,
                StoryboardSetter = (x, a) => { ((HitStyle)x).NormalColor.b = a; }
            },
            new()
            {
                ID = TimestampIDs.NormalColor_A,
                Name = "Normal Color A",
                StoryboardGetter = (x) => ((HitStyle)x).NormalColor.a,
                StoryboardSetter = (x, a) => { ((HitStyle)x).NormalColor.a = a; }
            },
            #endregion

            #region Catch Note Color
            new()
            {
                ID = TimestampIDs.CatchColor_R,
                Name = "Catch Color R",
                StoryboardGetter = (x) => ((HitStyle)x).CatchColor.r,
                StoryboardSetter = (x, a) => { ((HitStyle)x).CatchColor.r = a; }
            },
            new()
            {
                ID = TimestampIDs.CatchColor_G,
                Name = "Catch Color G",
                StoryboardGetter = (x) => ((HitStyle)x).CatchColor.g,
                StoryboardSetter = (x, a) => { ((HitStyle)x).CatchColor.g = a; }
            },
            new()
            {
                ID = TimestampIDs.CatchColor_B,
                Name = "Catch Color B",
                StoryboardGetter = (x) => ((HitStyle)x).CatchColor.b,
                StoryboardSetter = (x, a) => { ((HitStyle)x).CatchColor.b = a; }
            },
            new()
            {
                ID = TimestampIDs.CatchColor_A,
                Name = "Catch Color A",
                StoryboardGetter = (x) => ((HitStyle)x).CatchColor.a,
                StoryboardSetter = (x, a) => { ((HitStyle)x).CatchColor.a = a; }
            },
            #endregion

            #region Hold Note Color (Tail)
            new()
            {
                ID = TimestampIDs.HoldTailColor_R,
                Name = "Hold Tail Color R",
                StoryboardGetter = (x) => ((HitStyle)x).HoldTailColor.r,
                StoryboardSetter = (x, a) => { ((HitStyle)x).HoldTailColor.r = a; }
            },
            new()
            {
                ID = TimestampIDs.HoldTailColor_G,
                Name = "Hold Tail Color G",
                StoryboardGetter = (x) => ((HitStyle)x).HoldTailColor.g,
                StoryboardSetter = (x, a) => { ((HitStyle)x).HoldTailColor.g = a; }
            },
            new()
            {
                ID = TimestampIDs.HoldTailColor_B,
                Name = "Hold Tail Color B",
                StoryboardGetter = (x) => ((HitStyle)x).HoldTailColor.b,
                StoryboardSetter = (x, a) => { ((HitStyle)x).HoldTailColor.b = a; }
            },
            new()
            {
                ID = TimestampIDs.HoldTailColor_A,
                Name = "Hold Tail Color A",
                StoryboardGetter = (x) => ((HitStyle)x).HoldTailColor.a,
                StoryboardSetter = (x, a) => { ((HitStyle)x).HoldTailColor.a = a; }
            },
            #endregion
        };

        public HitStyle DeepClone()
        {
            HitStyle clone = new()
            {
                Name = Name,
                MainMaterial = MainMaterial,
                MainColorTarget = MainColorTarget,
                NormalColor = new Color(NormalColor.r, NormalColor.g, NormalColor.b, NormalColor.a),
                CatchColor = new Color(CatchColor.r, CatchColor.g, CatchColor.b, CatchColor.a),
                HoldTailMaterial = HoldTailMaterial,
                HoldTailColorTarget = HoldTailColorTarget,
                HoldTailColor = new Color(HoldTailColor.r, HoldTailColor.g, HoldTailColor.b, HoldTailColor.a),
                Storyboard = Storyboard.SelfReference(),
                
                // UUID CANNOT BE CLONED
                UUID = 0
            };

            return clone;
        }
    }

    [System.Serializable]
    public class LaneGroup : DirtyTrackedStoryboardable, IDeepClonable<LaneGroup>, IUuidIdentifiableChartObject
    {
        public ulong UUID { get; set; }
        public string  Name;
        public Vector3 Position;
        public Vector3 Rotation;
        public string  Group;
        public ulong   GroupUuid;
        public uint    ZOrder = Chart.UnassignedZOrder;

        public override TimestampType[] timestampTypes => ThisTimestampTypes;
        public static TimestampType[] ThisTimestampTypes = {
            #region Position
            new()
            {
                ID = TimestampIDs.Position_X,
                Name = "Position X",
                StoryboardGetter = (x) => ((LaneGroup)x).Position.x,
                StoryboardSetter = (x, a) => { ((LaneGroup)x).Position.x = a; }
            },
            new()
            {
                ID = TimestampIDs.Position_Y,
                Name = "Position Y",
                StoryboardGetter = (x) => ((LaneGroup)x).Position.y,
                StoryboardSetter = (x, a) => { ((LaneGroup)x).Position.y = a; }
            },
            new()
            {
                ID = TimestampIDs.Position_Z,
                Name = "Position Z",
                StoryboardGetter = (x) => ((LaneGroup)x).Position.z,
                StoryboardSetter = (x, a) => { ((LaneGroup)x).Position.z = a; }
            },
            #endregion

            #region Rotation
            new()
            {
                ID = TimestampIDs.Rotation_X,
                Name = "Rotation X",
                StoryboardGetter = (x) => ((LaneGroup)x).Rotation.x,
                StoryboardSetter = (x, a) => { ((LaneGroup)x).Rotation.x = a; }
            },
            new()
            {
                ID = TimestampIDs.Rotation_Y,
                Name = "Rotation Y",
                StoryboardGetter = (x) => ((LaneGroup)x).Rotation.y,
                StoryboardSetter = (x, a) => { ((LaneGroup)x).Rotation.y = a; }
            },
            new()
            {
                ID = TimestampIDs.Rotation_Z,
                Name = "Rotation Z",
                StoryboardGetter = (x) => ((LaneGroup)x).Rotation.z,
                StoryboardSetter = (x, a) => { ((LaneGroup)x).Rotation.z = a; }
            },
            #endregion
        };

        public LaneGroup DeepClone()
        {
            LaneGroup clone = new()
            {
                Name = Name,
                Position = new Vector3(Position.x, Position.y, Position.z),
                Rotation = new Vector3(Rotation.x, Rotation.y, Rotation.z),
                Storyboard = Storyboard.SelfReference(),
                Group = Group,
                GroupUuid = GroupUuid,
                ZOrder = ZOrder,
                
                // UUID CANNOT BE CLONED
                UUID = 0
            };

            return clone;
        }
    }

    [System.Serializable]
    public class LanePosition
    {
        [FormerlySerializedAs("StartPos")] public Vector2 StartPosition;
        [FormerlySerializedAs("EndPos")]   public Vector2 EndPosition;
        public                                    float   Offset;
    }

    [System.Serializable]
    public class Lane : DirtyTrackedStoryboardable, IDeepClonable<Lane>, IUuidIdentifiableChartObject
    {
        public ulong UUID { get; set; }
        public string Name;

        public List<HitObject> Objects   = new();
        public List<LaneStep>  LaneSteps = new();

        [FormerlySerializedAs("Offset")]
        public Vector3 Position;

        [FormerlySerializedAs("OffsetRotation")]
        public Vector3 Rotation;

        public string Group;
        public ulong  GroupUuid;
        public uint   ZOrder = Chart.UnassignedZOrder;

        public int   StyleIndex = 0;
        public ulong StyleUuid;

        public LanePosition GetLanePosition(float time, float laneTime, Metronome timing)
        {
            float offset = 0;
            float timeT = timing.ToSeconds(time);
            float laneTimeT = timing.ToSeconds(laneTime);
            float curtime = laneTimeT;
            List<LaneStep> steps = new();

            for (var a = 0; a < LaneSteps.Count; a++)
            {
                var step = (LaneStep)LaneSteps[a]
                    .GetStoryboardableObject(laneTime);

                steps.Add(step);

                float t = timing.ToSeconds(step.Offset);
                offset += step.Speed * (Mathf.Max(t, laneTimeT) - curtime);
                curtime = Mathf.Max(t, laneTimeT);

                if (Mathf.Approximately(time, step.Offset))
                {
                    return new LanePosition
                    {
                        StartPosition = step.StartPointPosition,
                        EndPosition = step.EndPointPosition,
                        Offset = laneTime < time ? offset : float.NaN
                    };
                }
                else if (time < step.Offset)
                {
                    if (a == 0)
                        return new LanePosition
                        {
                            StartPosition = step.StartPointPosition,
                            EndPosition = step.EndPointPosition,
                            Offset = laneTime < time ? offset : float.NaN
                        };

                    LaneStep previousStep = steps[a - 1];
                    float percentageDifference = (time - previousStep.Offset) / (step.Offset - previousStep.Offset);

                    if (step.IsLinear)
                        return new LanePosition
                        {
                            StartPosition = Vector2.LerpUnclamped(previousStep.StartPointPosition, step.StartPointPosition, percentageDifference),
                            EndPosition = Vector2.LerpUnclamped(previousStep.EndPointPosition, step.EndPointPosition, percentageDifference),
                            Offset = laneTime < time ? offset + (timeT - t) * step.Speed : BeatPosition.NaN
                        };
                    else
                        return new LanePosition
                        {
                            StartPosition = new Vector2(Mathf.LerpUnclamped(previousStep.StartPointPosition.x, step.StartPointPosition.x, step.StartEaseX.Get(percentageDifference)),
                                Mathf.LerpUnclamped(previousStep.StartPointPosition.y, step.StartPointPosition.y, step.StartEaseY.Get(percentageDifference))),
                            EndPosition = new Vector2(Mathf.LerpUnclamped(previousStep.EndPointPosition.x, step.EndPointPosition.x, step.EndEaseX.Get(percentageDifference)),
                                Mathf.LerpUnclamped(previousStep.EndPointPosition.y, step.EndPointPosition.y, step.EndEaseY.Get(percentageDifference))),
                            Offset = laneTime < time ? offset + (timeT - t) * step.Speed : BeatPosition.NaN
                        };
                }
            }

            {
                // Array[^x] == Array[Array.Count - x]
                float t = timing.ToSeconds(steps[^1].Offset);

                return new LanePosition
                {
                    StartPosition = steps[^1].StartPointPosition,
                    EndPosition = steps[^1].EndPointPosition,
                    Offset = laneTime < time ? offset + (timeT - t) * LaneSteps[^1].Speed : float.NaN
                };
            }
        }

        // More as offset
        public override TimestampType[] timestampTypes => ThisTimestampTypes;
        public static TimestampType[] ThisTimestampTypes = 
        {
            #region Position
            new()
            {
                ID = TimestampIDs.Offset_X,
                Name = "Position X",
                StoryboardGetter = (x) => ((Lane)x).Position.x,
                StoryboardSetter = (x, a) => { ((Lane)x).Position.x = a; }
            },
            new()
            {
                ID = TimestampIDs.Offset_Y,
                Name = "Position Y",
                StoryboardGetter = (x) => ((Lane)x).Position.y,
                StoryboardSetter = (x, a) => { ((Lane)x).Position.y = a; }
            },
            new()
            {
                ID = TimestampIDs.Offset_Z,
                Name = "Position Z",
                StoryboardGetter = (x) => ((Lane)x).Position.z,
                StoryboardSetter = (x, a) => { ((Lane)x).Position.z = a; }
            },
            #endregion

            #region Rotation
            new()
            {
                ID = TimestampIDs.OffsetRotation_X,
                Name = "Rotation X",
                StoryboardGetter = (x) => ((Lane)x).Rotation.x,
                StoryboardSetter = (x, a) => { ((Lane)x).Rotation.x = a; }
            },
            new()
            {
                ID = TimestampIDs.OffsetRotation_Y,
                Name = "Rotation Y",
                StoryboardGetter = (x) => ((Lane)x).Rotation.y,
                StoryboardSetter = (x, a) => { ((Lane)x).Rotation.y = a; }
            },
            new()
            {
                ID = TimestampIDs.OffsetRotation_Z,
                Name = "Rotation Z",
                StoryboardGetter = (x) => ((Lane)x).Rotation.z,
                StoryboardSetter = (x, a) => { ((Lane)x).Rotation.z = a; }
            },
            #endregion
        };

        public Lane DeepClone()
        {
            Lane clone = new()
            {
                Name = Name,
                Position = new Vector3(Position.x, Position.y, Position.z),
                Rotation = new Vector3(Rotation.x, Rotation.y, Rotation.z),
                Group = Group,
                GroupUuid = GroupUuid,
                ZOrder = ZOrder,
                StyleIndex = StyleIndex,
                StyleUuid = StyleUuid,
                Storyboard = Storyboard.SelfReference(),
                
                // UUID CANNOT BE CLONED
                UUID = 0
            };

            foreach (HitObject obj in Objects)
                clone.Objects.Add(obj.DeepClone());

            foreach (LaneStep step in LaneSteps)
                clone.LaneSteps.Add(step.DeepClone());

            return clone;
        }
    }

    [System.Serializable]
    public class LaneStep : DirtyTrackedStoryboardable, IDeepClonable<LaneStep>, IUuidIdentifiableChartObject
    {
        public ulong UUID { get; set; }
        public BeatPosition Offset = new();

        [FormerlySerializedAs("StartPos")]
        public                      Vector2        StartPointPosition;
        [SerializeReference] public IEaseDirective StartEaseX = new BasicEaseDirective(EaseFunction.Linear, EaseMode.In);
        [SerializeReference] public IEaseDirective StartEaseY = new BasicEaseDirective(EaseFunction.Linear, EaseMode.In);

        [FormerlySerializedAs("EndPos")]
        public                      Vector2        EndPointPosition;
        [SerializeReference] public IEaseDirective EndEaseX = new BasicEaseDirective(EaseFunction.Linear, EaseMode.In);
        [SerializeReference] public IEaseDirective EndEaseY = new BasicEaseDirective(EaseFunction.Linear, EaseMode.In);

        public float Speed = 1;

        public bool IsLinear => 
            StartEaseX is BasicEaseDirective startEaseX && 
            StartEaseY is BasicEaseDirective startEaseY && 
        
            EndEaseX   is BasicEaseDirective endEaseX && 
            EndEaseY   is BasicEaseDirective endEaseY &&
        
            startEaseX.Function == EaseFunction.Linear && 
            startEaseY.Function == EaseFunction.Linear && 
        
            endEaseX.Function   == EaseFunction.Linear && 
            endEaseY.Function   == EaseFunction.Linear;

        public override TimestampType[] timestampTypes => ThisTimestampTypes;
        public static TimestampType[] ThisTimestampTypes = 
        {
            #region Start Position
            new()
            {
                ID = TimestampIDs.StartPos_X,
                Name = "Start Position X",
                StoryboardGetter = (x) => ((LaneStep)x).StartPointPosition.x,
                StoryboardSetter = (x, a) => { ((LaneStep)x).StartPointPosition.x = a; }
            },
            new()
            {
                ID = TimestampIDs.StartPos_Y,
                Name = "Start Position Y",
                StoryboardGetter = (x) => ((LaneStep)x).StartPointPosition.y,
                StoryboardSetter = (x, a) => { ((LaneStep)x).StartPointPosition.y = a; }
            },
            #endregion

            #region End Position
            new()
            {
                ID = TimestampIDs.EndPos_X,
                Name = "End Position X",
                StoryboardGetter = (x) => ((LaneStep)x).EndPointPosition.x,
                StoryboardSetter = (x, a) => { ((LaneStep)x).EndPointPosition.x = a; }
            },
            new()
            {
                ID = TimestampIDs.EndPos_Y,
                Name = "End Position Y",
                StoryboardGetter = (x) => ((LaneStep)x).EndPointPosition.y,
                StoryboardSetter = (x, a) => { ((LaneStep)x).EndPointPosition.y = a; }
            },
            #endregion

            new()
            {
                ID = TimestampIDs.Speed,
                Name = "Speed",
                StoryboardGetter = (x) => ((LaneStep)x).Speed,
                StoryboardSetter = (x, a) => { ((LaneStep)x).Speed = a; }
            }
        };

        public LaneStep DeepClone()
        {
            LaneStep clone = new()
            {
                Offset = Offset,
                StartPointPosition = new Vector2(StartPointPosition.x, StartPointPosition.y),
                StartEaseX = StartEaseX,
                StartEaseY = StartEaseY,
                EndPointPosition = new Vector2(EndPointPosition.x, EndPointPosition.y),
                EndEaseX = EndEaseX,
                EndEaseY = EndEaseY,
                Speed = Speed,
                Storyboard = Storyboard.SelfReference(),
                
                // UUID CANNOT BE CLONED
                UUID = 0
            };

            return clone;
        }
    }

    public static class InternalChartTool
    {
        // How far the highlight and glow are pushed away from the background. Kept low
        // so the cue still reads as the colour of the note it is carrying.
        const float HighlightContrastShift = 0.15f;
        const float GlowContrastShift      = 0.25f;

        const float HighlightOpacity = 0.5f;
        const float GlowOpacity      = 0.8f;

        // Luminance gap between note and background at which the shift reaches full
        // strength. Below it the shift scales down proportionally.
        const float ContrastDeltaRange = 0.5f;

        static float Luminance(Color color)
        {
            return color.r * 0.2126f + color.g * 0.7152f + color.b * 0.0722f;
        }

        // Signed by how the note already sits against its background: a note brighter
        // than the field pushes brighter still, a darker one pushes darker. That extends
        // the contrast the chart author already chose instead of imposing a direction,
        // and it works on both the dark and light backgrounds in the library.
        // Continuous on purpose - both note and background colours are storyboardable,
        // and a hard threshold would pop as either animated across the crossover.
        static float ContrastDirection(Color baseColor, Color background)
        {
            return Mathf.Clamp((Luminance(baseColor) - Luminance(background)) / ContrastDeltaRange, -1, 1);
        }

        public static (Color highlight, Color glow) CalculateSimultaneousColors(Color baseColor, Color background)
        {
            float direction = ContrastDirection(baseColor, background);
            Color target    = direction >= 0 ? Color.white : Color.black;
            float weight    = Mathf.Abs(direction);

            Color highlight = Color.Lerp(baseColor, target, weight * HighlightContrastShift);
            highlight.a = baseColor.a * HighlightOpacity;

            Color glow = Color.Lerp(baseColor, target, weight * GlowContrastShift);
            glow.a = baseColor.a * GlowOpacity;

            return (highlight, glow);
        }

        public static Material LoadStyleMaterial(string type, string id)
        {
            Material mat = Resources.Load<Material>($"Materials/{type}/{id}");
            if (mat) return mat;
            mat = Resources.Load<Material>($"Materials/{type}/Default");
            return mat;
        }
    }

    [System.Serializable]
    public class HitObject : DirtyTrackedStoryboardable, IDeepClonable<HitObject>, IUuidIdentifiableChartObject
    {
        public ulong UUID { get; set; }
        public HitType      Type;
        public BeatPosition Offset = new();
        public float        Position;
        public float        Length;
        public float        HoldLength = 0;
        public bool         Flickable;
        [ToggleableFloat]
        public float        FlickDirection = float.NaN;

        public bool IsSimultaneous;

        public int   StyleIndex = 0;
        public ulong StyleUuid;

        public bool IsFake;

        public enum HitType
        {
            Normal,
            Catch
        }

        public override TimestampType[] timestampTypes => ThisTimestampTypes;
        public static TimestampType[] ThisTimestampTypes = 
        {
            new()
            {
                ID = TimestampIDs.Position,
                Name = "Position",
                StoryboardGetter = (x) => ((HitObject)x).Position,
                StoryboardSetter = (x, a) => { ((HitObject)x).Position = a; }
            },
            new()
            {
                ID = TimestampIDs.Length,
                Name = "Length",
                StoryboardGetter = (x) => ((HitObject)x).Length,
                StoryboardSetter = (x, a) => { ((HitObject)x).Length = a; }
            }
        };

        public HitObject DeepClone()
        {
            HitObject clone = new()
            {
                Type = Type,
                Offset = Offset,
                Position = Position,
                Length = Length,
                HoldLength = HoldLength,
                Flickable = Flickable,
                FlickDirection = FlickDirection,
                StyleIndex = StyleIndex,
                StyleUuid = StyleUuid,
                IsFake = IsFake,
                Storyboard = Storyboard.SelfReference(),
                
                // UUID CANNOT BE CLONED
                UUID = 0
            };

            return clone;
        }
    }

    public enum CoordinateMode
    {
        Local,
        Group,
        Global
    }
}