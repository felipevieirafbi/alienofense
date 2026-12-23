using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ChronoCoalition.Core.Telemetry;
using NUnit.Framework;

namespace ChronoCoalition.Tests.EditMode
{
    public sealed class TelemetryEmitterTests
    {
        private sealed class FakeTimeProvider : ITimeProvider
        {
            public DateTime CurrentUtc;

            public FakeTimeProvider(DateTime startUtc)
            {
                CurrentUtc = DateTime.SpecifyKind(startUtc, DateTimeKind.Utc);
            }

            public DateTime UtcNow
            {
                get { return CurrentUtc; }
            }

            public long UnixSecondsNow
            {
                get { return new DateTimeOffset(CurrentUtc).ToUnixTimeSeconds(); }
            }

            public void AdvanceSeconds(double seconds)
            {
                CurrentUtc = CurrentUtc.AddSeconds(seconds);
            }
        }

        private sealed class FakeTelemetrySink : ITelemetrySink
        {
            public readonly List<TelemetryEvent> Events = new List<TelemetryEvent>();
            public bool Enabled = true;
            public int FlushCount;
            public bool ThrowOnEmit;
            public bool ThrowOnFlush;

            public bool IsEnabled
            {
                get { return Enabled; }
            }

            public void Emit(in TelemetryEvent telemetryEvent)
            {
                if (ThrowOnEmit)
                {
                    throw new InvalidOperationException("Simulated emit failure");
                }

                Events.Add(telemetryEvent);
            }

            public void Flush()
            {
                FlushCount += 1;
                if (ThrowOnFlush)
                {
                    throw new InvalidOperationException("Simulated flush failure");
                }
            }
        }

        private static TelemetryEmitter CreateEmitter(FakeTelemetrySink sink, FakeTimeProvider time)
        {
            return new TelemetryEmitter(
                sink,
                time,
                "00000000-0000-4000-8000-000000000001",
                "00000000-0000-4000-8000-00000000aaaa",
                "0.1.0-greybox",
                "editor_win");
        }

        [Test]
        public void Allowlist_ContainsExactNineteenCanonicalEvents()
        {
            string[] expected =
            {
                "session_started",
                "session_ended",
                "base_station_interacted",
                "weapon_upgraded",
                "hero_unlocked",
                "run_started",
                "wave_spawned",
                "tower_destroyed",
                "player_damaged",
                "anchor_damaged",
                "retreat_triggered",
                "run_ended",
                "draft_offered",
                "draft_picked",
                "era_event_triggered",
                "era_event_resolved",
                "free_bait_skin_unlocked",
                "cosmetic_shop_opened",
                "friend_rank_viewed"
            };

            Assert.AreEqual(19, TelemetryAllowlist.AllowedEvents.Count);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.IsTrue(TelemetryAllowlist.IsEventAllowed(expected[i]), "Esperado na allowlist: " + expected[i]);
            }

            Assert.IsFalse(TelemetryAllowlist.IsEventAllowed("unknown_event"));
            Assert.IsFalse(TelemetryAllowlist.IsEventAllowed(""));
            Assert.IsFalse(TelemetryAllowlist.IsEventAllowed(null));
        }

        [Test]
        public void Serializer_ProducesSingleLineJsonWithAllTwelveRootFields()
        {
            FakeTelemetrySink sink = new FakeTelemetrySink();
            FakeTimeProvider time = new FakeTimeProvider(new DateTime(2026, 12, 22, 15, 30, 0, 123, DateTimeKind.Utc));
            TelemetryEmitter emitter = CreateEmitter(sink, time);
            emitter.SetContext("hub", null, null);

            emitter.Track("session_started", new Dictionary<string, object>
            {
                { "telemetry_opt_in", true },
                { "res_bucket", "1920x1080" },
                { "note", "linha1\nlinha2\"aspas\"" }
            });

            Assert.AreEqual(1, sink.Events.Count);
            string line = TelemetrySerializer.ToJsonLine(sink.Events[0]);

            Assert.IsFalse(line.Contains("\n"));
            Assert.IsFalse(line.Contains("\r"));

            string[] requiredKeys =
            {
                "\"schema_version\":",
                "\"event_id\":",
                "\"event_name\":",
                "\"ts_utc\":",
                "\"session_id\":",
                "\"anon_player_id\":",
                "\"build_version\":",
                "\"mode\":",
                "\"era_id\":null",
                "\"hero_id\":null",
                "\"platform\":",
                "\"payload\":"
            };

            for (int i = 0; i < requiredKeys.Length; i++)
            {
                StringAssert.Contains(requiredKeys[i], line);
            }

            StringAssert.Contains("\"ts_utc\":\"2026-12-22T15:30:00.123Z\"", line);
            StringAssert.Contains("\\n", line);
            StringAssert.Contains("\\\"aspas\\\"", line);
        }

        [Test]
        public void Track_DiscardsUnknownEventAndStripsPiiKeysAndValues()
        {
            FakeTelemetrySink sink = new FakeTelemetrySink();
            FakeTimeProvider time = new FakeTimeProvider(new DateTime(2026, 12, 22, 15, 30, 0, DateTimeKind.Utc));
            TelemetryEmitter emitter = CreateEmitter(sink, time);

            emitter.Track("custom_debug_event", new Dictionary<string, object> { { "x", 1 } });
            Assert.AreEqual(0, sink.Events.Count);

            Dictionary<string, object> dirty = new Dictionary<string, object>
            {
                { "run_id", "r-0001" },
                { "email", "user@example.com" },
                { "user_email", "user@example.com" },
                { "name", "Fulano" },
                { "nome", "Fulano" },
                { "username", "player1" },
                { "nickname", "nick1" },
                { "ip", "192.168.0.10" },
                { "path", "C:\\Users\\demo\\file.jsonl" },
                { "filepath", "/home/demo/file.jsonl" },
                { "phone", "555-0100" },
                { "device_id", "HWID-123" },
                { "serial", "SER-999" },
                { "mac", "00:11:22:33:44:55" },
                { "token", "tok_secret" },
                { "secret", "s" },
                { "password", "pw" },
                { "source", "alice@example.com" },
                { "entry_point", "10.0.0.1" },
                { "unlock_trigger", "C:\\Users\\alice\\saves" },
                { "nested_obj", new Dictionary<string, object> { { "a", 1 } } },
                { "tower_index", 1 }
            };

            emitter.Track("tower_destroyed", dirty);

            Assert.AreEqual(1, sink.Events.Count);
            IReadOnlyDictionary<string, object> payload = sink.Events[0].Payload;
            Assert.AreEqual(2, payload.Count);
            Assert.AreEqual("r-0001", payload["run_id"]);
            Assert.AreEqual(1, payload["tower_index"]);
        }

        [Test]
        public void Track_PayloadIsImmutableAfterEmit()
        {
            FakeTelemetrySink sink = new FakeTelemetrySink();
            FakeTimeProvider time = new FakeTimeProvider(new DateTime(2026, 12, 22, 15, 30, 0, DateTimeKind.Utc));
            TelemetryEmitter emitter = CreateEmitter(sink, time);

            List<string> offered = new List<string> { "dano_extra", "projetil_duplo", "cura_por_abate" };
            Dictionary<string, object> payload = new Dictionary<string, object>
            {
                { "run_id", "r-0001" },
                { "offered_ids", offered }
            };

            emitter.Track("draft_offered", payload);
            payload["run_id"] = "mutated";
            offered.Add("hacked");

            Assert.AreEqual("r-0001", sink.Events[0].Payload["run_id"]);
            IList<object> storedList = sink.Events[0].Payload["offered_ids"] as IList<object>;
            Assert.IsNotNull(storedList);
            Assert.AreEqual(3, storedList.Count);
        }

        [Test]
        public void OptOutViaNullSink_DropsEventsAndClearsPendingDamage()
        {
            FakeTelemetrySink sink = new FakeTelemetrySink();
            FakeTimeProvider time = new FakeTimeProvider(new DateTime(2026, 12, 22, 15, 30, 0, DateTimeKind.Utc));
            TelemetryEmitter emitter = CreateEmitter(sink, time);

            emitter.TrackDamaged("player_damaged", "player", "homem_clava", 12f, 88f, false);
            emitter.SetSink(NullTelemetrySink.Instance);
            Assert.IsFalse(emitter.IsEnabled);

            emitter.Track("run_started", new Dictionary<string, object> { { "run_id", "r-0001" } });
            emitter.FlushPendingDamage(true);

            emitter.SetSink(sink);
            Assert.IsTrue(emitter.IsEnabled);
            emitter.FlushPendingDamage(true);
            Assert.AreEqual(0, sink.Events.Count);

            emitter.Track("run_started", new Dictionary<string, object> { { "run_id", "r-0002" } });
            Assert.AreEqual(1, sink.Events.Count);
        }

        [Test]
        public void TrackDamaged_ThrottlesTwoSecondsAndFlushesImmediatelyOnLethal()
        {
            FakeTelemetrySink sink = new FakeTelemetrySink();
            FakeTimeProvider time = new FakeTimeProvider(new DateTime(2026, 12, 22, 15, 30, 0, DateTimeKind.Utc));
            TelemetryEmitter emitter = CreateEmitter(sink, time);

            emitter.TrackDamaged("player_damaged", "player", "atirador_estilingue", 10f, 90f, false);
            time.AdvanceSeconds(0.5);
            emitter.TrackDamaged("player_damaged", "player", "atirador_estilingue", 18f, 72f, false);
            time.AdvanceSeconds(1.0);
            emitter.FlushPendingDamage(false);
            Assert.AreEqual(0, sink.Events.Count);

            time.AdvanceSeconds(0.6); // total 2.1s desde o primeiro golpe
            emitter.FlushPendingDamage(false);
            Assert.AreEqual(1, sink.Events.Count);
            Assert.AreEqual(28.0, (double)sink.Events[0].Payload["damage_total"], 0.001);
            Assert.AreEqual(2, sink.Events[0].Payload["hit_count"]);
            Assert.AreEqual(false, sink.Events[0].Payload["is_lethal"]);

            emitter.TrackDamaged("anchor_damaged", "torre_de_estase", "homem_clava", 20f, 40f, false);
            time.AdvanceSeconds(0.4);
            emitter.TrackDamaged("anchor_damaged", "torre_de_estase", "homem_clava", 40f, 0f, true);

            Assert.AreEqual(2, sink.Events.Count);
            Assert.AreEqual("anchor_damaged", sink.Events[1].EventName);
            Assert.AreEqual("torre_de_estase", sink.Events[1].Payload["target_type"]);
            Assert.AreEqual(60.0, (double)sink.Events[1].Payload["damage_total"], 0.001);
            Assert.AreEqual(2, sink.Events[1].Payload["hit_count"]);
            Assert.AreEqual(true, sink.Events[1].Payload["is_lethal"]);
        }

        [Test]
        public void RotateAnonPlayerId_AndAutoRotateAtThirtyDays()
        {
            FakeTelemetrySink sink = new FakeTelemetrySink();
            DateTime start = new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
            FakeTimeProvider time = new FakeTimeProvider(start);
            TelemetryEmitter emitter = CreateEmitter(sink, time);

            long created = time.UnixSecondsNow;
            time.AdvanceSeconds(29 * 86400);
            Assert.IsFalse(emitter.ShouldAutoRotate(created, 30));

            time.AdvanceSeconds(86400);
            Assert.IsTrue(emitter.ShouldAutoRotate(created, 30));

            string oldId = emitter.AnonPlayerId;
            emitter.RotateAnonPlayerId(null);
            Assert.AreNotEqual(oldId, emitter.AnonPlayerId);
            Assert.IsTrue(Regex.IsMatch(emitter.AnonPlayerId, "^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$"));
        }

        [Test]
        public void SinkExceptions_AreSwallowedAndCounted()
        {
            FakeTelemetrySink sink = new FakeTelemetrySink { ThrowOnEmit = true, ThrowOnFlush = true };
            FakeTimeProvider time = new FakeTimeProvider(new DateTime(2026, 12, 22, 15, 30, 0, DateTimeKind.Utc));
            TelemetryEmitter emitter = CreateEmitter(sink, time);

            Assert.DoesNotThrow(() => emitter.Track("session_started"));
            Assert.DoesNotThrow(() => emitter.Flush());
            Assert.AreEqual(2, emitter.DroppedByErrorCount);
        }

        [Test]
        public void Phase2FullLoopSchema_EmitsValidJsonLinesWithRequiredPayloadFieldsAndZeroPii()
        {
            FakeTelemetrySink sink = new FakeTelemetrySink();
            FakeTimeProvider time = new FakeTimeProvider(new DateTime(2026, 12, 23, 8, 0, 0, 0, DateTimeKind.Utc));
            TelemetryEmitter emitter = CreateEmitter(sink, time);
            emitter.SetContext("solo", "era_01_primitiva", "grey");

            emitter.Track("session_started", new Dictionary<string, object> { { "telemetry_opt_in", true } });
            emitter.Track("run_started", new Dictionary<string, object> { { "run_id", "run-a8-01" } });
            emitter.Track("wave_spawned", new Dictionary<string, object>
            {
                { "run_id", "run-a8-01" },
                { "tower_index", 0 },
                { "wave_index", 1 },
                { "tower_wave_index", 1 },
                { "enemy_count", 3 }
            });
            emitter.Track("wave_spawned", new Dictionary<string, object>
            {
                { "run_id", "run-a8-01" },
                { "tower_index", 1 },
                { "wave_index", 2 },
                { "tower_wave_index", 1 },
                { "enemy_count", 4 }
            });
            emitter.TrackDamaged("player_damaged", "player", "clubman", 150f, 0f, true);
            emitter.Track("tower_destroyed", new Dictionary<string, object>
            {
                { "run_id", "run-a8-01" },
                { "tower_index", 0 },
                { "tower_id", "T1" }
            });
            emitter.Track("draft_offered", new Dictionary<string, object>
            {
                { "run_id", "run-a8-01" },
                { "draft_index", 0 },
                { "offered_ids", new List<string> { "pulso_ecoante", "frenesi_enxame", "couraca_ambar" } }
            });
            emitter.Track("draft_picked", new Dictionary<string, object>
            {
                { "run_id", "run-a8-01" },
                { "draft_index", 0 },
                { "picked_id", "pulso_ecoante" },
                { "decision_s", 1.25 }
            });
            emitter.TrackDamaged("anchor_damaged", "ancora_temporal", "clubman", 1000f, 0f, true);
            emitter.Track("run_ended", new Dictionary<string, object>
            {
                { "run_id", "run-a8-01" },
                { "outcome", "victory" },
                { "duration_s", 31.4 },
                { "wall_duration_s", 33.1 },
                { "towers_destroyed", 3 }
            });
            emitter.Track("session_ended", new Dictionary<string, object> { { "reason", "showcase_complete" } });

            Assert.AreEqual(11, sink.Events.Count);

            string[] requiredRootKeys =
            {
                "\"schema_version\":\"1.0.0\"",
                "\"event_id\":",
                "\"event_name\":",
                "\"ts_utc\":",
                "\"session_id\":",
                "\"anon_player_id\":",
                "\"build_version\":",
                "\"mode\":",
                "\"era_id\":",
                "\"hero_id\":",
                "\"platform\":",
                "\"payload\":"
            };

            Regex emailRx = new Regex(@"[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}", RegexOptions.CultureInvariant);
            Regex pathRx = new Regex(@"([A-Za-z]:\\Users\\|/Users/|/home/[^/\s]+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            Regex ipv4Rx = new Regex(@"\b(?:(?:25[0-5]|2[0-4]\d|1?\d?\d)\.){3}(?:25[0-5]|2[0-4]\d|1?\d?\d)\b", RegexOptions.CultureInvariant);
            Regex tokenRx = new Regex(@"(Bearer\s+[A-Za-z0-9\-_.]+|AIza[0-9A-Za-z\-_]{10,}|sk-[0-9A-Za-z\-_]{10,})", RegexOptions.CultureInvariant);

            int lastWaveIndex = 0;
            for (int i = 0; i < sink.Events.Count; i++)
            {
                TelemetryEvent evt = sink.Events[i];
                string line = TelemetrySerializer.ToJsonLine(in evt);
                Assert.IsFalse(line.Contains("\n") || line.Contains("\r"), "Linha JSON deve ser unica: " + evt.EventName);

                for (int k = 0; k < requiredRootKeys.Length; k++)
                {
                    StringAssert.Contains(requiredRootKeys[k], line);
                }

                Assert.IsFalse(emailRx.IsMatch(line), "Email vazado em " + evt.EventName);
                Assert.IsFalse(pathRx.IsMatch(line), "Caminho local vazado em " + evt.EventName);
                Assert.IsFalse(ipv4Rx.IsMatch(line), "IPv4 vazado em " + evt.EventName);
                Assert.IsFalse(tokenRx.IsMatch(line), "Token vazado em " + evt.EventName);

                if (evt.EventName == "wave_spawned")
                {
                    int wIdx = Convert.ToInt32(evt.Payload["wave_index"]);
                    Assert.Greater(wIdx, lastWaveIndex);
                    lastWaveIndex = wIdx;
                    Assert.IsTrue(evt.Payload.ContainsKey("tower_wave_index"));
                }
                else if (evt.EventName == "player_damaged" || evt.EventName == "anchor_damaged")
                {
                    Assert.AreEqual(true, evt.Payload["is_lethal"]);
                }
                else if (evt.EventName == "run_ended")
                {
                    Assert.IsTrue(evt.Payload.ContainsKey("duration_s"));
                    Assert.IsTrue(evt.Payload.ContainsKey("wall_duration_s"));
                }
            }
        }

        [Test]
        public void PiiPatternsInsideAllowedKeysAndCollections_AreStrippedBeforeSerialization()
        {
            FakeTelemetrySink sink = new FakeTelemetrySink();
            FakeTimeProvider time = new FakeTimeProvider(new DateTime(2026, 12, 23, 8, 5, 0, 0, DateTimeKind.Utc));
            TelemetryEmitter emitter = CreateEmitter(sink, time);

            emitter.Track("draft_offered", new Dictionary<string, object>
            {
                { "run_id", "alice@example.com" },
                { "source_type", @"C:\Users\teste\arquivo.jsonl" },
                { "reason", "/home/teste/save" },
                { "entry_point", "192.168.1.42" },
                { "offered_ids", new List<string> { "pulso_ecoante", "bob@example.com" } },
                { "nested_obj", new Dictionary<string, object> { { "leak", "secret@example.com" } } },
                { "draft_index", 2 }
            });

            Assert.AreEqual(1, sink.Events.Count);
            string line = TelemetrySerializer.ToJsonLine(sink.Events[0]);

            StringAssert.Contains("\"draft_index\":2", line);
            StringAssert.DoesNotContain("alice@example.com", line);
            StringAssert.DoesNotContain("bob@example.com", line);
            StringAssert.DoesNotContain("secret@example.com", line);
            StringAssert.DoesNotContain("Users\\teste", line);
            StringAssert.DoesNotContain("Users\\\\teste", line);
            StringAssert.DoesNotContain("/home/teste", line);
            StringAssert.DoesNotContain("192.168.1.42", line);
            StringAssert.DoesNotContain("offered_ids", line);
            StringAssert.DoesNotContain("nested_obj", line);
        }

        [Test]
        public void ForwardSlashPaths_Tokens_AndMacAddressesInsideAllowedKeys_AreStripped()
        {
            FakeTelemetrySink sink = new FakeTelemetrySink();
            FakeTimeProvider time = new FakeTimeProvider(new DateTime(2026, 12, 23, 8, 10, 0, 0, DateTimeKind.Utc));
            TelemetryEmitter emitter = CreateEmitter(sink, time);

            emitter.Track("draft_offered", new Dictionary<string, object>
            {
                { "reason", "C:/Users/demo/log.jsonl" },
                { "run_id", "Bearer eyJabc.def.ghi" },
                { "source_type", "AIzaSyDummyKey1234567890" },
                { "entry_point", "sk-proj1234567890abcdef" },
                { "unlock_trigger", "00:11:22:33:44:55" },
                { "offered_ids", new List<string> { "pulso_ecoante", "ghp_1234567890abcdefghij" } },
                { "draft_index", 1 }
            });

            Assert.AreEqual(1, sink.Events.Count);
            string line = TelemetrySerializer.ToJsonLine(sink.Events[0]);

            StringAssert.Contains("\"draft_index\":1", line);
            StringAssert.DoesNotContain("Users/demo", line);
            StringAssert.DoesNotContain("Bearer ", line);
            StringAssert.DoesNotContain("AIzaSyDummyKey1234567890", line);
            StringAssert.DoesNotContain("sk-proj1234567890abcdef", line);
            StringAssert.DoesNotContain("00:11:22:33:44:55", line);
            StringAssert.DoesNotContain("ghp_1234567890abcdefghij", line);
            StringAssert.DoesNotContain("offered_ids", line);
        }

        [Test]
        public void AllNineteenCanonicalEvents_SerializeAsValidSingleLineJsonWithoutPii()
        {
            FakeTelemetrySink sink = new FakeTelemetrySink();
            FakeTimeProvider time = new FakeTimeProvider(new DateTime(2026, 12, 23, 8, 15, 0, 0, DateTimeKind.Utc));
            TelemetryEmitter emitter = CreateEmitter(sink, time);
            emitter.SetContext("solo", "era_01_primitiva", "grey");

            foreach (string eventName in TelemetryAllowlist.AllowedEvents)
            {
                emitter.Track(eventName, new Dictionary<string, object>
                {
                    { "run_id", "r-all-19" },
                    { "wave_index", 1 },
                    { "tower_index", 0 },
                    { "ok", true }
                });
            }

            Assert.AreEqual(19, sink.Events.Count);

            string[] requiredRootKeys =
            {
                "\"schema_version\":\"1.0.0\"",
                "\"event_id\":",
                "\"event_name\":",
                "\"ts_utc\":",
                "\"session_id\":",
                "\"anon_player_id\":",
                "\"build_version\":",
                "\"mode\":",
                "\"era_id\":",
                "\"hero_id\":",
                "\"platform\":",
                "\"payload\":"
            };

            Regex piiRx = new Regex(
                @"([A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}|[A-Za-z]:[/\\]Users[/\\]|/Users/|/home/[^/\s]+|\b(?:(?:25[0-5]|2[0-4]\d|1?\d?\d)\.){3}(?:25[0-5]|2[0-4]\d|1?\d?\d)\b|Bearer\s+[A-Za-z0-9\-_.=]+|AIza[0-9A-Za-z\-_]{10,}|sk-[0-9A-Za-z\-_]{10,}|ghp_[0-9A-Za-z]{20,}|\b(?:[0-9A-Fa-f]{2}[:-]){5}[0-9A-Fa-f]{2}\b)",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            for (int i = 0; i < sink.Events.Count; i++)
            {
                TelemetryEvent evt = sink.Events[i];
                string line = TelemetrySerializer.ToJsonLine(in evt);
                Assert.IsFalse(line.Contains("\n") || line.Contains("\r"), "Quebra de linha em " + evt.EventName);
                for (int k = 0; k < requiredRootKeys.Length; k++)
                {
                    StringAssert.Contains(requiredRootKeys[k], line);
                }
                Assert.IsFalse(piiRx.IsMatch(line), "PII detectada em " + evt.EventName);
            }
        }
    }
}
