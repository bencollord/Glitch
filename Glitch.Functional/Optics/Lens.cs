namespace Glitch.Functional.Optics;

public readonly record struct Lens<TFocus, TValue>
{
    private readonly Func<TFocus, TValue> getter;
    private readonly Func<TFocus, TValue, TFocus> setter;

    public Lens(Func<TFocus, TValue> getter, Func<TFocus, TValue, TFocus> setter)
    {
        this.getter = getter;
        this.setter = setter;
    }

    public Lens(Func<TFocus, TValue> getter, Func<TFocus, TValue, TValue, TFocus> setter)
        : this(getter, (focus, newValue) => setter(focus, getter(focus), newValue))
    {
    }

    /// <summary>
    /// Creates a new <see cref="Lens{TFocus, TValue}"/> from the provided get and set functions.
    /// </summary>
    /// <param name="get"></param>
    /// <param name="set"></param>
    /// <returns></returns>
    public static Lens<TFocus, TValue> New(Func<TFocus, TValue> get, Func<TFocus, TValue, TFocus> set) => new(get, set);

    /// <summary>
    /// Creates a new <see cref="Lens{TFocus, TValue}"/> from the provided get and set functions.
    /// The set function takes both the old value and the new value as arguments,
    /// thus allowing things such as replacing an item in an immutable collection.
    /// </summary>
    /// <param name="get"></param>
    /// <param name="set"></param>
    /// <returns></returns>
    public static Lens<TFocus, TValue> New(Func<TFocus, TValue> get, Func<TFocus, TValue, TValue, TFocus> set) => new(get, set);

    public TValue Get(TFocus focus) => getter(focus);

    public TFocus Set(TFocus focus, TValue value) => setter(focus, value);

    public Func<TFocus, TFocus> Set(TValue value)
    {
        var self = this;
        return focus => self.Set(focus, value);
    }

    public Func<TValue, TFocus> Set(TFocus focus)
    {
        var self = this;
        return value => self.Set(focus, value);
    }

    public Func<TFocus, TFocus> Update(Func<TValue, TValue> update)
    {
        var self = this;
        return focus => self.Set(focus, update(self.Get(focus)));
    }

    public TFocus Update(TFocus focus, Func<TValue, TValue> update) => Set(focus, update(Get(focus)));

    public Lens<TFocus, TDeeper> Compose<TDeeper>(Func<TValue, TDeeper> get, Func<TValue, TDeeper, TValue> set)
        => Compose(new Lens<TValue, TDeeper>(get, set));

    public Lens<TFocus, TDeeper> Compose<TDeeper>(Lens<TValue, TDeeper> other)
    {
        var self = this;
        return new(f => other.Get(self.Get(f)),
                   (f, v) => self.Set(f, other.Set(self.Get(f), v)));
    }

    public Prism<TFocus, TDeeper> Compose<TDeeper>(Prism<TValue, TDeeper> prism)
    {
        var self = this;
        return Prism.New<TFocus, TValue>(f => Option.Some(self.Get(f)), Set).Compose(prism);
    }
}
