using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Terraria;
using Terraria.ModLoader;
using StudyToPlay.Common.UI;

namespace StudyToPlay.Common.Systems;

/// <summary>
/// One question bank per local tModLoader save directory, shared by every world.
/// The file is managed by the mod; players edit it through the in-game menu.
/// </summary>
public static class StudyQuestionBank
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static string ConfigDirectory => Path.Combine(Main.SavePath, "ModConfigs");
    private static string FilePath => Path.Combine(ConfigDirectory, "StudyToPlay_Questions.json");

    public static List<StudyQuestion> Questions { get; private set; } = StudyQuestion.CreateDefaults();

    public static void Load()
    {
        try
        {
            Directory.CreateDirectory(ConfigDirectory);

            if (File.Exists(FilePath))
            {
                var loaded = JsonSerializer.Deserialize<List<StudyQuestion>>(File.ReadAllText(FilePath), JsonOptions);
                Questions = Sanitize(loaded);
            }
            else
            {
                Questions = StudyQuestion.CreateDefaults();
                Save();
            }
        }
        catch (Exception e)
        {
            Questions = StudyQuestion.CreateDefaults();
            ModContent.GetInstance<StudyToPlay>().Logger.Warn(
                "Could not load the global question bank. Using defaults. " + e);
        }
    }

    public static bool Save()
    {
        try
        {
            Directory.CreateDirectory(ConfigDirectory);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(Questions, JsonOptions));
            return true;
        }
        catch (Exception e)
        {
            ModContent.GetInstance<StudyToPlay>().Logger.Warn("Could not save the global question bank. " + e);
            return false;
        }
    }

    public static bool Add(StudyQuestion question)
    {
        if (Questions.Count >= 500 || !IsValid(question))
            return false;

        Questions.Add(question);
        if (Save())
            return true;

        Questions.RemoveAt(Questions.Count - 1);
        return false;
    }

    public static bool Replace(int index, StudyQuestion question)
    {
        if (index < 0 || index >= Questions.Count || !IsValid(question))
            return false;

        StudyQuestion previous = Questions[index];
        Questions[index] = question;
        if (Save())
            return true;

        Questions[index] = previous;
        return false;
    }

    public static bool Delete(int index)
    {
        if (index < 0 || index >= Questions.Count)
            return false;

        StudyQuestion removed = Questions[index];
        Questions.RemoveAt(index);
        if (Save())
            return true;

        Questions.Insert(index, removed);
        return false;
    }

    private static bool IsValid(StudyQuestion q) =>
        q != null &&
        !string.IsNullOrWhiteSpace(q.Prompt) &&
        q.Prompt.Length <= 180 &&
        q.Answers != null &&
        q.Answers.Count == 4 &&
        q.Answers.All(a => !string.IsNullOrWhiteSpace(a) && a.Length <= 180) &&
        (q.Category == null || q.Category.Length <= 180) &&
        q.CorrectIndex >= 0 &&
        q.CorrectIndex < 4;

    private static List<StudyQuestion> Sanitize(List<StudyQuestion> source)
    {
        if (source == null)
            return StudyQuestion.CreateDefaults();

        var cleaned = source.Where(IsValid).Take(500).ToList();
        foreach (var question in cleaned)
        {
            if (string.IsNullOrWhiteSpace(question.Category))
                question.Category = "General";
        }

        return cleaned;
    }
}
