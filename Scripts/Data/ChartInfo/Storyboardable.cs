using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using JANOARG.Shared.Utils.Animation;

// TODO: REWRITE THIS ASAP

namespace JANOARG.Shared.Data.ChartInfo
{
    // Dictionary<TimestampIDs, T> boxes the enum key on every Equals/GetHashCode call
    // (TryGetValue, indexer) unless given an explicit comparer — this one compares/hashes
    // via the underlying int, avoiding that per-call heap allocation entirely.
    internal sealed class TimestampIDsComparer : IEqualityComparer<TimestampIDs>
    {
        public static readonly TimestampIDsComparer Instance = new();

        public bool Equals(TimestampIDs x, TimestampIDs y) => (int)x == (int)y;
        public int GetHashCode(TimestampIDs obj) => (int)obj;
    }

    [Serializable]
    public class Timestamp : IDeepClonable<Timestamp>, IUuidIdentifiableChartObject
    {
        [FormerlySerializedAs("Time")]
        public BeatPosition Offset;

        public float  Duration;
        public TimestampIDs ID;
        public float  From = float.NaN;
        public float  Target;

        [SerializeReference]
        public IEaseDirective Easing = new BasicEaseDirective(EaseFunction.Linear, EaseMode.In);

        public ulong UUID { get; set; }

        public Timestamp DeepClone()
        {
            var clone = new Timestamp
            {
                Offset = Offset,
                Duration = Duration,
                ID = ID,
                From = From,
                Target = Target,
                Easing = Easing,
                
                // UUID CANNOT BE CLONED
                UUID = 0
            };

            return clone;
        }
    }
    
    public class TimestampType
    {
        public TimestampIDs                        ID;
        public string                        Name;
        public Func<Storyboardable, float>   StoryboardGetter;
        public Action<Storyboardable, float> StoryboardSetter;
    }

    [Serializable]
    public class Storyboard : IList, IList<Timestamp>
    {
        public  List<Timestamp>              Timestamps = new();
        private Dictionary<int, Timestamp[]> _TypeCache = new();

        // Bumped on every mutation so consumers that cache derived state (e.g.
        // DirtyTrackedStoryboardable's per-type advance index) can detect that the storyboard
        // was edited after they last read it.
        private int _Version;

        public int Version => _Version;

        public int Count => Timestamps.Count;

        public bool IsReadOnly => false;

        public bool IsFixedSize => (Timestamps as IList).IsFixedSize;

        public bool IsSynchronized => (Timestamps as IList).IsSynchronized;

        public object SyncRoot => (Timestamps as IList).SyncRoot;

        object IList.this[int index] {
            get
            {
                return Timestamps[index];
            }
            set
            {
                (Timestamps as IList)[index] = value;
                InvalidateCache();
            }
        }
        public Timestamp this[int index] {
            get
            {
                return Timestamps[index];
            }
            set
            {
                Timestamps[index] = value;
                InvalidateCache();
            }
        }
        public void Add(Timestamp timestamp)
        {
            Timestamps.Add(timestamp);
            Timestamps.Sort((x, y) => x.Offset.CompareTo(y.Offset));

            InvalidateCache();
        }
        
        public void InvalidateCache()
        {
            _TypeCache.Clear();
            _Version++;
        }

        public Timestamp[] FromType(TimestampIDs type)
        {
            if (_TypeCache.TryGetValue((int)type, out Timestamp[] array))
                return array;

            // Deliberately loops rather than using Where(x => x.ID == type): capturing the
            // parameter puts a display class allocation at method entry, ahead of the cache
            // check above, so every call pays it whether or not it reaches this point.
            var count = 0;

            foreach (Timestamp timestamp in Timestamps)
                if (timestamp.ID == type)
                    count++;

            array = new Timestamp[count];

            var index = 0;

            foreach (Timestamp timestamp in Timestamps)
                if (timestamp.ID == type)
                    array[index++] = timestamp;

            _TypeCache[(int)type] = array;

            return array;
        }
    
        public Storyboard SelfReference()
        {
            var clone = new Storyboard();
            foreach (Timestamp timestamp in Timestamps) 
                clone.Timestamps.Add(timestamp.DeepClone());

            return clone;
        }

        public int IndexOf(Timestamp item)
        {
            return Timestamps.IndexOf(item);
        }
        public void Insert(int index, Timestamp item)
        {
            Timestamps.Insert(index, item);
            InvalidateCache();
        }
        public void RemoveAt(int index)
        {
            Timestamps.RemoveAt(index);
            InvalidateCache();
        }
        public void Clear()
        {
            Timestamps.Clear();
            InvalidateCache();
        }
        public bool Contains(Timestamp item)
        {
            return Timestamps.Contains(item);
        }
        public void CopyTo(Timestamp[] array, int arrayIndex)
        {
            Timestamps.CopyTo(array, arrayIndex);
        }
        public bool Remove(Timestamp item)
        {
            bool result = Timestamps.Remove(item);
            InvalidateCache();
            return result;
        }
        public IEnumerator<Timestamp> GetEnumerator()
        {
            return Timestamps.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return Timestamps.GetEnumerator();
        }

        public int Add(object value)
        {
            int result = (Timestamps as IList).Add(value);
            InvalidateCache();
            return result;
        }

        public bool Contains(object value)
        {
            return Contains((Timestamp)value);
        }

        public int IndexOf(object value)
        {
            return IndexOf((Timestamp)value);
        }

        public void Insert(int index, object value)
        {
            Insert(index, (Timestamp)value);
        }

        public void Remove(object value)
        {
            Remove((Timestamp)value);
        }

        public void CopyTo(Array array, int index)
        {
            CopyTo((Timestamp[])array, index);
        }
    }

    public abstract class Storyboardable
    {
        internal static readonly Array srTimestampIDValues = Enum.GetValues(typeof(TimestampIDs));
        
        public Storyboard Storyboard = new();

        public abstract TimestampType[] timestampTypes { get; }

        public Storyboardable GetStoryboardableObject(float time)
        {
            var obj = (Storyboardable)MemberwiseClone();

            UpdateStoryboardObject(time, obj);

            return obj;
        }

        /// <summary>
        /// Writes this object's storyboarded values at <paramref name="time"/> into
        /// <paramref name="target"/>, which the caller owns and keeps between calls.
        ///
        /// Same evaluation as <see cref="GetStoryboardableObject"/> without the clone, and
        /// unlike <see cref="Advance"/> it holds no state, so time may move in either
        /// direction. Only storyboarded fields are written — the caller is responsible for
        /// target's other fields matching this object.
        /// </summary>
        public void UpdateStoryboardObject(float time, Storyboardable target)
        {
            foreach (TimestampType timestampType in timestampTypes)
            {
                Timestamp[] storyboard = Storyboard.FromType(timestampType.ID);

                float value = timestampType.StoryboardGetter(this);

                foreach (Timestamp timestamp in storyboard)
                    if (time >= timestamp.Offset + timestamp.Duration)
                        value = timestamp.Target;
                    else if (time > timestamp.Offset)
                    {
                        if (!float.IsNaN(timestamp.From))
                            value = timestamp.From;

                        value = Mathf.LerpUnclamped(
                            value,
                            timestamp.Target,
                            timestamp.Easing.Get((time - timestamp.Offset) / timestamp.Duration)
                        );

                        // Don't break — a later overlapping timestamp may also be active.
                    }
                    else
                        break;

                timestampType.StoryboardSetter(target, value);
            }
        }

        protected float[] CurrentValues;

        protected float CurrentTime;

        public virtual void Advance(float time)
        {
            // fast path: nothing to animate. must run before allocating CurrentValues,
            // since most storyboardables have no timestamps.
            if (Storyboard.Timestamps.Count == 0)
            {
                CurrentTime = time;
                return;
            }

            // Initialize current value of each timestamp type if they don't exist
            if (CurrentValues == null) 
            {
                CurrentValues = new float[srTimestampIDValues.Length];
            
                foreach (TimestampType timestampType in timestampTypes)
                    CurrentValues[(int)timestampType.ID] = timestampType.StoryboardGetter(this);
            }

            bool removedAny = false;

            foreach (TimestampType timestampType in timestampTypes)
            {
                float value = CurrentValues[(int)timestampType.ID];

                // Use FromType for sorted, cached iteration — same source as GetStoryboardableObject.
                Timestamp[] timestamps = Storyboard.FromType(timestampType.ID);

                foreach (Timestamp timestamp in timestamps)
                {
                    if (time < timestamp.Offset)
                        break;

                    if (time < timestamp.Offset + timestamp.Duration)
                    {
                        // In-progress: never delete — time may revisit this range on scrub.
                        // Don't break — a later overlapping timestamp may also be active.
                        if (!float.IsNaN(timestamp.From))
                            CurrentValues[(int)timestampType.ID] = value = timestamp.From;

                        value = Mathf.LerpUnclamped(value, timestamp.Target, timestamp.Easing.Get((time - timestamp.Offset) / timestamp.Duration));
                    }
                    else
                    {
                        // Completed: safe to bake into CurrentValues.
                        // Remove directly from Timestamps list and invalidate once at the end
                        // (only if something was actually removed) rather than per deletion.
                        CurrentValues[(int)timestampType.ID] = value = timestamp.Target;
                        Storyboard.Timestamps.Remove(timestamp);
                        removedAny = true;
                    }
                }

                timestampType.StoryboardSetter(this, value);
            }

            // Only invalidate when something was actually removed: the cache maps type -> sorted
            // Timestamp[] over Storyboard.Timestamps, so it is only stale after a removal. Skipping
            // the clear on the common frames lets FromType keep returning its cached arrays instead
            // of reallocating one per timestamp type every frame.
            if (removedAny)
                Storyboard.InvalidateCache();

            CurrentTime = time;
        }

        /// <summary>
        /// Resets Advance state so the next call reinitializes from base object values.
        /// Call on retry, loop, or any non-forward time jump.
        /// </summary>
        public void Reset()
        {
            CurrentValues = null;
        }
    }

    public abstract class DirtyTrackedStoryboardable : Storyboardable
    {
        public bool IsDirty;

        // Per-type index into FromType's sorted array — replaces the Queue.
        // Non-destructive: we advance the index forward but never remove from the storyboard.
        // Completed timestamps are baked into CurrentValues; the index just tracks how far we've gone.
        private Dictionary<TimestampIDs, int> _TimestampIndex;

        // The Storyboard.Version the indices above were built against. Any edit invalidates every
        // index — including the exhausted sentinel — so they must be dropped and rebuilt.
        private int _TimestampVersion = -1;

        // Sentinel index meaning "every timestamp of this type is already baked into
        // CurrentValues, forward time can never change it again" — since time only moves
        // forward within a single Advance() sequence (Reset() is required for scrubbing
        // backward), once a type reaches this state we can skip FromType()/the scan loop
        // for it on every subsequent call instead of re-checking it every frame forever.
        // Only valid while the storyboard is unchanged — see _TimestampVersion.
        private const int ExhaustedIndex = int.MaxValue;

        public override void Advance(float time)
        {
            // fast path: nothing to animate. must run before allocating CurrentValues /
            // _TimestampIndex. most lane steps and hit objects have no timestamps, and those
            // allocations caused the first-advance GC spikes.
            if (Storyboard.Timestamps.Count == 0)
            {
                CurrentTime = time;
                return;
            }

            if (CurrentValues == null)
            {
                CurrentValues = new float[srTimestampIDValues.Length];
                _TimestampIndex = new Dictionary<TimestampIDs, int>(TimestampIDsComparer.Instance);

                foreach (TimestampType timestampType in timestampTypes)
                    CurrentValues[(int)timestampType.ID] = timestampType.StoryboardGetter(this);
            }
            else if (_TimestampVersion != Storyboard.Version)
            {
                // The storyboard was edited since the last Advance — a timestamp may have been
                // added after a type was marked exhausted, so every cached index is stale.
                _TimestampIndex.Clear();
            }

            _TimestampVersion = Storyboard.Version;

            foreach (TimestampType timestampType in timestampTypes)
            {
                float value = CurrentValues[(int)timestampType.ID];

                if (!_TimestampIndex.TryGetValue(timestampType.ID, out int index))
                    index = 0;

                if (index != ExhaustedIndex)
                {
                    // FromType returns a sorted, cached array — same source as GetStoryboardableObject.
                    Timestamp[] timestamps = Storyboard.FromType(timestampType.ID);

                    int firstInProgressIndex = -1;

                    while (index < timestamps.Length)
                    {
                        Timestamp timestamp = timestamps[index];

                        if (time < timestamp.Offset)
                            break;

                        if (time < timestamp.Offset + timestamp.Duration)
                        {
                            // In-progress: don't advance past it (time may re-enter this range on scrub),
                            // but do continue scanning for later overlapping timestamps.
                            if (firstInProgressIndex < 0)
                                firstInProgressIndex = index;

                            if (!float.IsNaN(timestamp.From))
                                CurrentValues[(int)timestampType.ID] = value = timestamp.From;

                            value = Mathf.LerpUnclamped(value, timestamp.Target, timestamp.Easing.Get((time - timestamp.Offset) / timestamp.Duration));
                            IsDirty = true;
                            index++;
                        }
                        else
                        {
                            // Completed: bake into CurrentValues and advance index.
                            CurrentValues[(int)timestampType.ID] = value = timestamp.Target;
                            IsDirty = true;
                            index++;
                        }
                    }

                    // Restore index to the first in-progress timestamp so scrubbing backward works.
                    _TimestampIndex[timestampType.ID] = firstInProgressIndex >= 0
                        ? firstInProgressIndex
                        : (index >= timestamps.Length ? ExhaustedIndex : index);
                }

                timestampType.StoryboardSetter(this, value);
            }

            CurrentTime = time;
        }

        public new void Reset()
        {
            base.Reset();
            _TimestampIndex = null;
            IsDirty = true;
        }
    }
}