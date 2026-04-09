/*
 * PROJECT: Eternal Quest
 * CREATIVITY ADDITIONAL:
 * - Level system: every 1000 points the player levels up (displayed alongside score).
 * - Negative goals: bad habits that make the player LOSE points each time they are recorded.
 *   This encourages abandoning bad habits, adding a realistic gamification layer.
 * - Completion bonus for Checklist goals (already required) and clear progress display.
 * - Full persistence: saves/loads all goal types, including negative ones, score and level.
 * 
 * The program meets all functional and design requirements (inheritance, polymorphism, encapsulation).
 */

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}