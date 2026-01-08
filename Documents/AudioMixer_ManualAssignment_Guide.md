# Audio Mixer - Manual Assignment Guide

## Overview
The Audio Category Manager now supports **manual assignment** of individual audio files to categories. You have full control over which files are assigned to which categories, and can leave files unassigned if desired.

## Key Features

### 1. **Manual Assignment Per File**
- Each audio file can be individually assigned to any category
- Change category assignments anytime using dropdown menus
- Unassign files when needed

### 2. **Unassigned Files View**
- All unassigned audio files are shown in a dedicated "⚠ Unassigned Audio Files" section
- Quick "Assign to..." menu for each file
- Batch assign all unassigned files to a category with one click

### 3. **Persistent Assignments**
- All manual assignments are saved automatically
- Assignments persist across editor sessions
- Stored in EditorPrefs (won't affect your project files)

## How to Use

### Opening the Manager
1. Go to **Tools > Audio System > Audio Category Manager**
2. Select "Audio Files" or "Both" view mode

### Assigning Individual Files

#### Method 1: From Category Groups
1. Find the file in its current category (or in Unassigned)
2. Click the **category dropdown** next to the file
3. Select the new category from the menu

#### Method 2: From Unassigned Section
1. Scroll to the "⚠ Unassigned Audio Files" section at the bottom
2. Click **"Assign to..."** next to any file
3. Choose the desired category from the menu

### Unassigning Files
1. Find the file in any category group
2. Click the **"Unassign"** button next to the file
3. The file moves to the Unassigned section

### Batch Operations
- **Assign All to SFX**: Click this button in the Unassigned section to assign all unassigned files to SFX at once
- You can modify this for other categories if needed

## Example Workflow

**Scenario**: You have 20 audio files, want most in SFX, a few in Music, and some unassigned.

1. Open Audio Category Manager
2. All 20 files appear in "⚠ Unassigned Audio Files"
3. Click "Assign to..." on "background_music.mp3" → Select "Music"
4. Click "Assign to..." on "menu_music.mp3" → Select "Music"
5. Click "Assign to..." on "explosion.mp3" → Select "SFX"
6. Click "Assign to..." on other sound effects → Select "SFX"
7. Leave the rest unassigned (or batch assign later)

**Result**:
- 2 files in Music category
- Several files in SFX category
- Remaining files stay in Unassigned section

## Category Dropdown Options
When you click the category dropdown for any file, you can choose from:
- **Music** - Background music, themes
- **SFX** - Sound effects (explosions, impacts, etc.)
- **Ambient** - Background ambience (wind, rain, etc.)
- **UI** - User interface sounds (clicks, hovers)
- **Voice** - Voice lines, dialogue

## Additional Features

### File Preview
- Click the **▶** button to preview any audio file
- Useful for identifying sounds before assignment

### Locate in Project
- Click the **◉** button to ping/select the file in the Project window
- Helps you find the original asset

### Search Filter
- Use the search box at the top to filter files by name
- Works across all categories and unassigned files

## Technical Details

### Data Persistence
- Assignments stored in: `EditorPrefs` with key `AudioCategoryManager_Assignments`
- Format: JSON serialization of GUID → Category mappings
- Data survives Unity restarts but is local to your machine

### Assignment Data Structure
```csharp
{
  "clipGuid": "abc123...",
  "category": "SFX",
  "isAssigned": true
}
```

### Unassigned vs Null
- **Not in dictionary**: File has never been touched → Unassigned
- **Value = null**: File was explicitly unassigned → Unassigned
- **Value = Category**: File has manual assignment → Appears in category

## Best Practices

1. **Start with Unassigned**: All files start unassigned, assign as needed
2. **Use Search**: For large projects, search to find specific files quickly
3. **Preview Before Assign**: Use the play button to verify the sound
4. **Batch Similar Sounds**: Assign similar sounds together
5. **Leave Test Files Unassigned**: Keep experimental/unused sounds unassigned

## Troubleshooting

### "All my files are unassigned"
- This is the default! Files need manual assignment
- Use batch assign or individually assign as needed

### "Assignments disappeared after restart"
- Check if EditorPrefs were cleared
- Re-assign files (future improvement: export/import assignments)

### "File appears in wrong category"
- Use the category dropdown to change it
- Click "Unassign" if it should be unassigned

### "Can't find a file"
- Use the search box to filter by name
- Check if file is in Unassigned section
- Make sure view mode is set to "Audio Files" or "Both"

## Related Documentation
- [Audio Mixer Setup Guide](AudioMixer_SetupGuide.md)
- [Audio System Usage Guide](AudioSystem_Usage.md)
- [Audio System Architecture](AudioSystem_Architecture.md)
