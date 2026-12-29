Partial Public Module Player

#Region "Play Manually"

    Public Sub Play_Manually(tev As TrackEventX)

        If tev.Type = EventType.MidiEvent Then
            RaiseEvent MidiOutShortMsg(tev.Status, tev.Data1, tev.Data2)
        Else
            If tev.DataX.Count > 0 Then
                Dim sysex(tev.DataX.Count) As Byte
                sysex(0) = tev.Status
                tev.DataX.CopyTo(sysex, 1)
                RaiseEvent MidiOutLongMsg(sysex)
            End If
        End If

    End Sub


#End Region

    ''' <summary>
    ''' Note-Durations in SequencePlayer related to fixed TPQ of 480
    ''' </summary>
    Public Enum NoteDuration
        Whole = 1920
        Half = 960
        Quarter = 480
        Eight = 240
        Sixteenth = 120
        Thirty_Second = 60
        Tri_Eight = 160
        Tri_Sixteenth = 80
        Tri_Thirty_Second = 40
    End Enum


    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="root"></param>
    ''' <param name="chd"></param>
    ''' <returns></returns>
    Public Function GetChordNotes(root As Byte, chd As Chord) As Byte()
        Dim barr() As Byte = {}
        If root > 128 Then Return barr
        ' if chd is Nothing then it is treated as 0 and will not be found
        If ChordIntervals.ContainsKey(chd) = False Then Return barr
        barr = ChordIntervals.Item(chd)

        ChordNoteList.Clear()

        Dim note As Byte

        For Each item In barr
            note = item + root
            If note <= 127 Then
                ChordNoteList.Add(item + root)
            End If
        Next

        Dim narr(ChordNoteList.Count - 1) As Byte           ' set UpperBound for array size
        ChordNoteList.CopyTo(narr)

        Return narr
    End Function

    Private ChordNoteList As New List(Of Byte)

    Public Enum Chord
        Major = 1               ' 0 +4 +7               ' avoid 0 conflict with Nothing
        Minor                   ' 0 +3 +7
        Dimished                ' 0 +3 +6
        Augmented               ' 0 +4 +8
        Dominant_7              ' 0 +4 +7 +10
        Sixth                   ' 0 +4 +7 +9
        Sus2                    ' 0 +2 +7
        Sus4                    ' 0 +5 +7
        Sus47                   ' 0 +5 +7 +10
        b5                      ' 0 +4 +6
    End Enum


    Private ReadOnly ChordIntervals As New Dictionary(Of Chord, Byte()) From
        {
        {Chord.Major, New Byte() {0, 4, 7}},
        {Chord.Minor, New Byte() {0, 3, 7}},
        {Chord.Sus4, New Byte() {0, 5, 7}},
        {Chord.Sus2, New Byte() {0, 2, 7}},
        {Chord.b5, New Byte() {0, 4, 6}},
        {Chord.Dimished, New Byte() {0, 3, 6}},
        {Chord.Augmented, New Byte() {0, 4, 8}},
        {Chord.dominant_7, New Byte() {0, 4, 7, 10}},
        {Chord.sixth, New Byte() {0, 4, 7, 9}},
        {Chord.Sus47, New Byte() {0, 5, 7, 10}}
        }



End Module
