# C# and .NET learning notes

Each note says what the feature is and where FitLab uses it.

## Types

- **`record`:** a class whose equality compares values, like a Kotlin `data class`. Used for all settings
  (`BandSettings`).
- **`with`:** copies a record and changes some properties, like Kotlin's `copy()`. See `Audiogram.With`.
- **`init`:** a property that can only be set while the object is being created. See `BandSettings`.
- **`field`:** the hidden variable behind a property, so a setter can validate without declaring one. See `BandSettings`.
- **`readonly record struct`:** a small value type stored without a heap allocation. See `BiquadCoefficients`.
- **Record equality and collections:** records compare collections by reference, so `EarSettings` and `EarAudiogram`
  write their own `Equals`.
- **Primary constructors:** parameters after the class name that the whole class can use, as in Kotlin. See `Compressor`.
- **Indexers:** `settings[Ear.Left]` works because `HearingAidSettings` defines `this[Ear ear]`.
- **`ImmutableArray<T>`:** an array that cannot change after creation, so it is safe to share between threads.
- **Nullable reference types:** `string?` may be null and `string` may not. The compiler checks, as in Kotlin.

## Expressions

- **Switch expressions:** `switch` that returns a value, like Kotlin's `when`. See `HearingLossGrade`.
- **Pattern matching:** `is { } path` means "not null, and call it `path`". See `ListeningViewModel`.
- **Collection expressions:** `[.. items]` builds a list or array from a sequence. Used everywhere.
- **Ranges:** `bytes[..^2]` is everything except the last two items. See `Packet`.
- **LINQ:** `Select`, `Where` and `Zip` are Kotlin's `map`, `filter` and `zip`, but lazy: they run when read.
- **Raw string literals:** `"""` text with no escaping. See `HtmlReportWriter`.
- **`u8` strings:** `"FL"u8` is a sequence of bytes. See `Packet`.

## Memory

- **`Span<T>`:** a view of part of an array without copying it. See `Packet.Decode` and `IEarProcessor`.
- **`stackalloc`:** a small buffer on the stack, so the audio loop allocates nothing. See `HearingAidProcessor`.
- **Denormal numbers:** values so close to zero that the processor slows down. See `BiquadFilter`.

## Async and threads

- **`async`/`await`:** like Kotlin's `suspend`, but the function returns a `Task`. After `await` in a UI method, the code
  continues on the UI thread.
- **`Task.Run`:** moves heavy work to another thread. See `ListeningRenderer`.
- **`CancellationToken`:** a stop signal passed down through calls. The callee has to check it.
- **Generic methods:** `RetryAsync<T>` retries any operation and returns its result. `Task` is not a `Task<T>`, so
  operations without a result go through a small overload. See `RetryingHearingDevice`.
- **Linked cancellation:** combines the user's cancel with a timeout. See `SimulatedHearingDevice`.
- **Exception filters:** `catch (...) when (...)` only catches if the condition is true. See `RetryingHearingDevice`.
- **`Lock`:** the lock type for the `lock` statement, like Java's `synchronized`. See `ClipSampleProvider`.
- **`using` and `IDisposable`:** closes files and devices reliably, like Java's try-with-resources.

## WPF and MVVM

- **Data binding:** XAML reads and writes view model properties by name. Views need almost no code.
- **`INotifyPropertyChanged`:** the event that tells WPF a property changed. Similar to observing a `StateFlow`.
- **Source generators:** `[ObservableProperty]` and `[RelayCommand]` make the toolkit write the repetitive code during the
  build. The other half of each `partial` class is generated.
- **`ICommand`:** a button action that also says whether it is allowed now, so WPF can grey the button out.
- **Dependency property:** a control property that XAML can bind to. See `FrequencyChart`.
- **Value converter:** changes a value between view model and view. See `EnumMatchConverter`.

## Projects

- **Dependency injection:** `App.xaml.cs` lists which class implements each interface, and the container builds the rest
  through constructors. Similar to Hilt or Koin.
- **`Directory.Build.props`:** settings shared by every project.
- **`Directory.Packages.props`:** one place for all package versions.
