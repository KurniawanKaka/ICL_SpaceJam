// IMission.cs
using System;

public interface IMission
{
    string MissionName { get; }
    bool IsCompleted { get; }

    void Activate();     // dipanggil saat fase ini dimulai
    void Deactivate();   // dipanggil saat fase berakhir (reset)

    event Action<IMission> OnCompleted;  // difire saat misi selesai
}