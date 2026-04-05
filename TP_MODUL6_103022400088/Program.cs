// See https://aka.ms/new-console-template for more information
using System;
using TP_MODUL6_103022400088;

SayaMusicTrack track = new SayaMusicTrack("Erika");

track.increasePlayCount(20);
track.increasePlayCount(30);

track.printTrackDetail();

Console.WriteLine("=== UJI PRECONDITION ===");
SayaMusicTrack trackTest1 = new SayaMusicTrack("Genjer Genjer");
trackTest1.printTrackDetail();

trackTest1.increasePlayCount(500);
trackTest1.printTrackDetail();

// --- Uji Exception Overflow pakai for loop ---
Console.WriteLine("\n=== UJI OVERFLOW ===");
SayaMusicTrack trackTest2 = new SayaMusicTrack("Overflow Test");

for (int i = 0; i < 300; i++)
{
    trackTest2.increasePlayCount(10000000);
}

trackTest2.printTrackDetail();
