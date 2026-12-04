using Lab3.Combat;

namespace Lab3.World;

public sealed record ExpeditionReport(int Seed, string LocationCode, string TacticCode, BattleReport Battle,
                                      Rewards Rewards);