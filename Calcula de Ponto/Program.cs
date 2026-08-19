using System;

class Program
{
    static void Main()
    {
        TimeSpan jornadaDiaria = TimeSpan.FromHours(8);

        // Margem máxima para antecipar a volta do almoço
        TimeSpan margemVoltaAlmoco = TimeSpan.FromMinutes(5);

        Console.WriteLine("=================================");
        Console.WriteLine("       CONTROLE DE HORAS");
        Console.WriteLine("=================================");
        Console.WriteLine();

        // ==========================================
        // SALDO INICIAL
        // ==========================================

        Console.Write("Você já possui horas devendo? (Sim/Nao): ");
        string possuiDivida = Console.ReadLine().Trim().ToLower();

        TimeSpan saldoTotal = TimeSpan.Zero;

        if (possuiDivida == "sim")
        {
            Console.WriteLine();

            Console.Write("Informe quantas horas está devendo (HH:mm): ");

            TimeSpan horasDevidas =
                TimeSpan.Parse(Console.ReadLine());

            saldoTotal = -horasDevidas;
        }

        Console.WriteLine();

        // ==========================================
        // TIPO DE REGISTRO
        // ==========================================

        Console.Write(
            "Você está registrando o dia de hoje ou vários dias? (Hoje/Dias): "
        );

        string tipoRegistro =
            Console.ReadLine().Trim().ToLower();

        DateTime ultimoDiaRegistrado = DateTime.MinValue;

        // ==========================================
        // REGISTRAR HOJE
        // ==========================================

        if (tipoRegistro == "hoje")
        {
            TimeSpan saldoDia = RegistrarDia(
                jornadaDiaria,
                true,
                out DateTime dataRegistro,
                out bool diaFinalizado,
                out TimeSpan? entrada,
                out TimeSpan? saidaAlmoco,
                out TimeSpan? voltaAlmoco
            );

            saldoTotal += saldoDia;

            ultimoDiaRegistrado = dataRegistro;

            // ==========================================
            // DIA AINDA NÃO TERMINOU
            // ==========================================

            if (!diaFinalizado)
            {
                Console.WriteLine();
                Console.WriteLine("=================================");
                Console.WriteLine("       REGISTRO DE HOJE");
                Console.WriteLine("=================================");

                MostrarPontosInformados(
                    entrada,
                    saidaAlmoco,
                    voltaAlmoco
                );

                // Planejamento começa hoje
                if (saldoTotal < TimeSpan.Zero)
                {
                    MostrarPlanejamentoRecuperacao(
                        saldoTotal.Duration(),
                        ultimoDiaRegistrado,
                        true,
                        entrada,
                        saidaAlmoco,
                        voltaAlmoco,
                        margemVoltaAlmoco
                    );
                }

                return;
            }
        }

        // ==========================================
        // REGISTRAR VÁRIOS DIAS
        // ==========================================

        else if (tipoRegistro == "dias")
        {
            Console.WriteLine();

            Console.Write("Quantos dias você deseja registrar? ");

            int quantidadeDias =
                int.Parse(Console.ReadLine());

            for (int i = 1; i <= quantidadeDias; i++)
            {
                Console.WriteLine();
                Console.WriteLine("---------------------------------");
                Console.WriteLine(
                    $"REGISTRO {i} DE {quantidadeDias}"
                );
                Console.WriteLine("---------------------------------");

                TimeSpan saldoDia = RegistrarDia(
                    jornadaDiaria,
                    false,
                    out DateTime dataRegistro,
                    out bool diaFinalizado,
                    out TimeSpan? entrada,
                    out TimeSpan? saidaAlmoco,
                    out TimeSpan? voltaAlmoco
                );

                saldoTotal += saldoDia;

                if (dataRegistro > ultimoDiaRegistrado)
                {
                    ultimoDiaRegistrado = dataRegistro;
                }
            }
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("Opção inválida.");
            return;
        }

        // ==========================================
        // RESULTADO FINAL
        // ==========================================

        Console.WriteLine();
        Console.WriteLine("=================================");
        Console.WriteLine("          SALDO ATUAL");
        Console.WriteLine("=================================");

        if (saldoTotal < TimeSpan.Zero)
        {
            Console.WriteLine(
                $"Você está devendo: " +
                $"{FormatarTempo(saldoTotal.Duration())}"
            );

            MostrarPlanejamentoRecuperacao(
                saldoTotal.Duration(),
                ultimoDiaRegistrado,
                false,
                null,
                null,
                null,
                margemVoltaAlmoco
            );
        }
        else if (saldoTotal > TimeSpan.Zero)
        {
            Console.WriteLine(
                $"Você possui crédito de: " +
                $"{FormatarTempo(saldoTotal)}"
            );
        }
        else
        {
            Console.WriteLine(
                "Seu saldo está zerado!"
            );
        }

        Console.WriteLine();
        Console.WriteLine(
            "Pressione qualquer tecla para sair..."
        );

        Console.ReadKey();
    }


    // ==========================================================
    // REGISTRA UM DIA
    // ==========================================================

    static TimeSpan RegistrarDia(
    TimeSpan jornadaDiaria,
    bool hoje,
    out DateTime data,
    out bool diaFinalizado,
    out TimeSpan? entradaRegistrada,
    out TimeSpan? saidaAlmocoRegistrada,
    out TimeSpan? voltaAlmocoRegistrada
)
    {
        diaFinalizado = true;

        entradaRegistrada = null;
        saidaAlmocoRegistrada = null;
        voltaAlmocoRegistrada = null;

        // ==========================================
        // DATA
        // ==========================================

        if (hoje)
        {
            data = DateTime.Today;

            Console.WriteLine();
            Console.WriteLine(
                $"Registrando o dia de hoje: {data:dd/MM/yyyy}"
            );

            Console.WriteLine();

            Console.Write(
                "Você terminou o dia? (Sim/Nao): "
            );

            string terminouDia =
                Console.ReadLine().Trim().ToLower();

            // ==========================================
            // DIA AINDA NÃO TERMINOU
            // ==========================================

            if (terminouDia != "sim")
            {
                diaFinalizado = false;

                Console.WriteLine();

                // --------------------------------------
                // ENTRADA
                // --------------------------------------

                Console.Write(
                    "Você já bateu o ponto de entrada? (Sim/Nao): "
                );

                string bateuEntrada =
                    Console.ReadLine().Trim().ToLower();

                if (bateuEntrada == "sim")
                {
                    Console.Write(
                        "Horário de entrada: "
                    );

                    TimeSpan entrada =
                        TimeSpan.Parse(
                            Console.ReadLine()
                        );

                    ValidarEntrada(entrada);

                    entradaRegistrada = entrada;
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Entrada ainda não registrada."
                    );

                    return TimeSpan.Zero;
                }

                // --------------------------------------
                // SAÍDA PARA ALMOÇO
                // --------------------------------------

                Console.WriteLine();

                Console.Write(
                    "Você já bateu o ponto de saída para almoço? (Sim/Nao): "
                );

                string bateuSaidaAlmoco =
                    Console.ReadLine().Trim().ToLower();

                if (bateuSaidaAlmoco == "sim")
                {
                    Console.Write(
                        "Horário de saída para almoço: "
                    );

                    TimeSpan saidaAlmoco =
                        TimeSpan.Parse(
                            Console.ReadLine()
                        );

                    if (saidaAlmoco <= entradaRegistrada.Value)
                    {
                        Console.WriteLine();
                        Console.WriteLine(
                            "A saída para almoço deve ser depois da entrada."
                        );

                        Environment.Exit(0);
                    }

                    saidaAlmocoRegistrada =
                        saidaAlmoco;
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Saída para almoço ainda não registrada."
                    );

                    return TimeSpan.Zero;
                }

                // --------------------------------------
                // VOLTA DO ALMOÇO
                // --------------------------------------

                Console.WriteLine();

                Console.Write(
                    "Você já bateu o ponto de volta do almoço? (Sim/Nao): "
                );

                string bateuVoltaAlmoco =
                    Console.ReadLine().Trim().ToLower();

                if (bateuVoltaAlmoco == "sim")
                {
                    Console.Write(
                        "Horário de volta do almoço: "
                    );

                    TimeSpan voltaAlmoco =
                        TimeSpan.Parse(
                            Console.ReadLine()
                        );

                    if (voltaAlmoco <= saidaAlmocoRegistrada.Value)
                    {
                        Console.WriteLine();
                        Console.WriteLine(
                            "A volta do almoço deve ser depois da saída para almoço."
                        );

                        Environment.Exit(0);
                    }

                    voltaAlmocoRegistrada =
                        voltaAlmoco;
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Volta do almoço ainda não registrada."
                    );

                    return TimeSpan.Zero;
                }

                // --------------------------------------
                // NÃO PEDE A SAÍDA
                // --------------------------------------

                Console.WriteLine();
                Console.WriteLine(
                    "O ponto de saída ainda não será informado."
                );

                return TimeSpan.Zero;
            }
        }
        else
        {
            // ==========================================
            // DIA ANTERIOR
            // ==========================================

            Console.WriteLine();

            Console.Write(
                "Data (dd/MM/yyyy): "
            );

            data =
                DateTime.Parse(
                    Console.ReadLine()
                );
        }

        // ==========================================
        // DIA FINALIZADO
        // ==========================================

        Console.WriteLine();

        Console.Write(
            "Horário de entrada: "
        );

        TimeSpan entradaFinal =
            TimeSpan.Parse(
                Console.ReadLine()
            );

        ValidarEntrada(entradaFinal);

        Console.Write(
            "Horário de saída para almoço: "
        );

        TimeSpan saidaAlmocoFinal =
            TimeSpan.Parse(
                Console.ReadLine()
            );

        Console.Write(
            "Horário de volta do almoço: "
        );

        TimeSpan voltaAlmocoFinal =
            TimeSpan.Parse(
                Console.ReadLine()
            );

        Console.Write(
            "Horário de saída: "
        );

        TimeSpan saidaFinal =
            TimeSpan.Parse(
                Console.ReadLine()
            );

        // ==========================================
        // VALIDAÇÕES
        // ==========================================

        if (saidaAlmocoFinal <= entradaFinal)
        {
            Console.WriteLine();
            Console.WriteLine(
                "A saída para almoço deve ser depois da entrada."
            );

            Environment.Exit(0);
        }

        if (voltaAlmocoFinal <= saidaAlmocoFinal)
        {
            Console.WriteLine();
            Console.WriteLine(
                "A volta do almoço deve ser depois da saída para almoço."
            );

            Environment.Exit(0);
        }

        if (saidaFinal <= voltaAlmocoFinal)
        {
            Console.WriteLine();
            Console.WriteLine(
                "A saída deve ser depois da volta do almoço."
            );

            Environment.Exit(0);
        }

        // ==========================================
        // CÁLCULO
        // ==========================================

        TimeSpan periodoManha =
            saidaAlmocoFinal - entradaFinal;

        TimeSpan periodoTarde =
            saidaFinal - voltaAlmocoFinal;

        TimeSpan totalTrabalhado =
            periodoManha + periodoTarde;

        TimeSpan saldoDia =
            totalTrabalhado - jornadaDiaria;

        // ==========================================
        // RESULTADO
        // ==========================================

        Console.WriteLine();
        Console.WriteLine(
            "=== RESULTADO DO DIA ==="
        );

        Console.WriteLine(
            $"Data: {data:dd/MM/yyyy}"
        );

        Console.WriteLine(
            $"Tempo trabalhado: {FormatarTempo(totalTrabalhado)}"
        );

        if (saldoDia < TimeSpan.Zero)
        {
            Console.WriteLine(
                $"Você está devendo: " +
                $"{FormatarTempo(saldoDia.Duration())}"
            );
        }
        else if (saldoDia > TimeSpan.Zero)
        {
            Console.WriteLine(
                $"Você está com crédito de: " +
                $"{FormatarTempo(saldoDia)}"
            );
        }
        else
        {
            Console.WriteLine(
                "Sua jornada está completa!"
            );
        }

        return saldoDia;
    }


    // ==========================================================
    // MOSTRA OS PONTOS JÁ INFORMADOS
    // ==========================================================

    static void MostrarPontosInformados(
        TimeSpan? entrada,
        TimeSpan? saidaAlmoco,
        TimeSpan? voltaAlmoco
    )
    {
        Console.WriteLine();

        Console.WriteLine(
            $"Entrada:           " +
            $"{FormatarPonto(entrada)}"
        );

        Console.WriteLine(
            $"Saída para almoço: " +
            $"{FormatarPonto(saidaAlmoco)}"
        );

        Console.WriteLine(
            $"Volta do almoço:   " +
            $"{FormatarPonto(voltaAlmoco)}"
        );

        Console.WriteLine(
            $"Saída:             NÃO REGISTRADA"
        );
    }


    // ==========================================================
    // PLANEJAMENTO
    // ==========================================================

    static void MostrarPlanejamentoRecuperacao(
    TimeSpan divida,
    DateTime ultimoDiaRegistrado,
    bool incluirHoje,
    TimeSpan? entradaHoje,
    TimeSpan? saidaAlmocoHoje,
    TimeSpan? voltaAlmocoHoje,
    TimeSpan margemVoltaAlmoco
)
    {
        Console.WriteLine();
        Console.WriteLine("=================================");
        Console.WriteLine("   PLANEJAMENTO DE RECUPERAÇÃO");
        Console.WriteLine("=================================");
        Console.WriteLine();

        Console.WriteLine(
            $"Total a recuperar: {FormatarTempo(divida)}"
        );

        Console.WriteLine();

        // ==========================================
        // MINUTOS EXTRAS POR DIA
        // ==========================================

        Console.Write(
            "Quantos minutos extras deseja fazer por dia? "
        );

        int minutosPorDia =
            int.Parse(Console.ReadLine());

        if (minutosPorDia <= 0)
        {
            Console.WriteLine();
            Console.WriteLine(
                "A quantidade de minutos precisa ser maior que zero."
            );

            return;
        }

        TimeSpan recuperacaoDiaria =
            TimeSpan.FromMinutes(minutosPorDia);

        Console.WriteLine();

        Console.WriteLine(
            $"Recuperação planejada por dia: " +
            $"{FormatarTempo(recuperacaoDiaria)}"
        );

        Console.WriteLine();

        // ==========================================
        // HORÁRIOS BASE DA JORNADA
        // ==========================================

        TimeSpan entradaBase =
            TimeSpan.FromHours(8);

        TimeSpan saidaAlmocoBase =
            TimeSpan.FromHours(12);

        TimeSpan voltaAlmocoBase =
            TimeSpan.FromHours(13);

        TimeSpan saidaBase =
            TimeSpan.FromHours(17);


        // ==========================================
        // PRIMEIRO DIA DO PLANEJAMENTO
        // ==========================================

        DateTime dataPlanejamento;

        if (incluirHoje)
        {
            // Se ainda está trabalhando hoje,
            // começa o planejamento hoje.
            dataPlanejamento = ultimoDiaRegistrado;
        }
        else
        {
            // Se todos os dias informados já terminaram,
            // começa no próximo dia útil.
            dataPlanejamento =
                ProximoDiaUtil(ultimoDiaRegistrado);
        }


        TimeSpan restante = divida;

        int numeroDia = 1;

        Console.WriteLine("---------------------------------");
        Console.WriteLine("PLANO");
        Console.WriteLine("---------------------------------");


        // ==========================================
        // LOOP
        // ==========================================

        while (restante > TimeSpan.Zero)
        {
            // Ignora sábado e domingo
            if (
                dataPlanejamento.DayOfWeek != DayOfWeek.Saturday &&
                dataPlanejamento.DayOfWeek != DayOfWeek.Sunday
            )
            {
                TimeSpan recuperarHoje;

                if (restante > recuperacaoDiaria)
                {
                    recuperarHoje = recuperacaoDiaria;
                }
                else
                {
                    recuperarHoje = restante;
                }


                // ==========================================
                // DISTRIBUIÇÃO
                // ==========================================

                TimeSpan[] distribuicao =
                    DistribuirRecuperacao(
                        recuperarHoje,
                        margemVoltaAlmoco
                    );

                TimeSpan minutosAlmoco =
                    distribuicao[0];

                TimeSpan minutosRetorno =
                    distribuicao[1];

                TimeSpan minutosSaida =
                    distribuicao[2];


                // ==========================================
                // DEFINIR HORÁRIOS DO DIA
                // ==========================================

                TimeSpan entrada;
                TimeSpan saidaAlmoco;
                TimeSpan voltaAlmoco;
                TimeSpan saida;


                // ==========================================
                // HOJE
                // ==========================================

                if (
                    incluirHoje &&
                    dataPlanejamento == ultimoDiaRegistrado
                )
                {
                    // Usa o que já foi registrado hoje.
                    entrada =
                        entradaHoje ?? entradaBase;

                    // Se ainda não bateu o almoço,
                    // usamos o horário-base para calcular
                    // a sugestão.
                    saidaAlmoco =
                        saidaAlmocoHoje ??
                        saidaAlmocoBase;

                    voltaAlmoco =
                        voltaAlmocoHoje ??
                        voltaAlmocoBase;

                    saida =
                        saidaBase;


                    // ==========================================
                    // APLICA RECUPERAÇÃO SOMENTE NO QUE
                    // AINDA NÃO FOI REGISTRADO
                    // ==========================================

                    if (!saidaAlmocoHoje.HasValue)
                    {
                        saidaAlmoco =
                            saidaAlmocoBase +
                            minutosAlmoco;
                    }

                    if (!voltaAlmocoHoje.HasValue)
                    {
                        voltaAlmoco =
                            voltaAlmocoBase -
                            minutosRetorno;
                    }

                    saida =
                        saidaBase +
                        minutosSaida;
                }

                // ==========================================
                // DIAS FUTUROS
                // ==========================================

                else
                {
                    // IMPORTANTE:
                    // Dias futuros SEMPRE começam com:
                    //
                    // 08:00
                    // 12:00
                    // 13:00
                    // 17:00

                    entrada =
                        entradaBase;

                    saidaAlmoco =
                        saidaAlmocoBase +
                        minutosAlmoco;

                    voltaAlmoco =
                        voltaAlmocoBase -
                        minutosRetorno;

                    saida =
                        saidaBase +
                        minutosSaida;
                }


                // ==========================================
                // SALDO RESTANTE
                // ==========================================

                TimeSpan saldoDepois =
                    restante -
                    recuperarHoje;


                // ==========================================
                // EXIBIÇÃO
                // ==========================================

                Console.WriteLine();

                Console.WriteLine(
                    $"{numeroDia}º dia - " +
                    $"{dataPlanejamento:dd/MM/yyyy} " +
                    $"({NomeDiaSemana(dataPlanejamento)})"
                );

                Console.WriteLine();

                Console.WriteLine(
                    $"Entrada:            {entrada:hh\\:mm}"
                );

                Console.WriteLine(
                    $"Saída almoço:       {saidaAlmoco:hh\\:mm}"
                );

                Console.WriteLine(
                    $"Volta almoço:       {voltaAlmoco:hh\\:mm}"
                );

                Console.WriteLine(
                    $"Saída:              {saida:hh\\:mm}"
                );

                Console.WriteLine();

                Console.WriteLine(
                    $"Recuperação almoço:  " +
                    $"+{minutosAlmoco.TotalMinutes:00} min"
                );

                Console.WriteLine(
                    $"Recuperação retorno: " +
                    $"+{minutosRetorno.TotalMinutes:00} min"
                );

                Console.WriteLine(
                    $"Recuperação saída:   " +
                    $"+{minutosSaida.TotalMinutes:00} min"
                );

                Console.WriteLine();

                Console.WriteLine(
                    $"Total recuperar:     " +
                    $"{FormatarTempo(recuperarHoje)}"
                );

                Console.WriteLine(
                    $"Restante:             " +
                    $"{FormatarTempo(saldoDepois)}"
                );


                // ==========================================
                // ATUALIZA
                // ==========================================

                restante =
                    saldoDepois;

                numeroDia++;
            }

            dataPlanejamento =
                dataPlanejamento.AddDays(1);
        }


        // ==========================================
        // FINAL
        // ==========================================

        Console.WriteLine();

        Console.WriteLine("---------------------------------");
        Console.WriteLine(
            "DÍVIDA QUITADA AO FINAL DO PLANO"
        );
        Console.WriteLine("---------------------------------");
    }


    // ==========================================================
    // DISTRIBUI RECUPERAÇÃO
    // ==========================================================

    static TimeSpan[] DistribuirRecuperacao(
    TimeSpan recuperacao,
    TimeSpan margemVoltaAlmoco
)
    {
        int total =
            (int)recuperacao.TotalMinutes;

        // Divide aproximadamente em 3 partes
        int almoco = total / 3;
        int retorno = total / 3;
        int saida = total - almoco - retorno;


        // ==========================================
        // LIMITE DA ANTECIPAÇÃO DO ALMOÇO
        // ==========================================

        int limiteRetorno =
            (int)margemVoltaAlmoco.TotalMinutes;

        if (retorno > limiteRetorno)
        {
            int excesso =
                retorno - limiteRetorno;

            retorno =
                limiteRetorno;

            // Joga o excesso para a saída
            saida += excesso;
        }


        return new TimeSpan[]
        {
        TimeSpan.FromMinutes(almoco),
        TimeSpan.FromMinutes(retorno),
        TimeSpan.FromMinutes(saida)
        };
    }


    // ==========================================================
    // VALIDA ENTRADA
    // ==========================================================

    static void ValidarEntrada(TimeSpan entrada)
    {
        if (entrada < TimeSpan.FromHours(8))
        {
            Console.WriteLine();

            Console.WriteLine(
                "Atenção: o horário de entrada " +
                "não pode ser antes das 08:00."
            );

            Environment.Exit(0);
        }
    }


    // ==========================================================
    // PRÓXIMO DIA ÚTIL
    // ==========================================================

    static DateTime ProximoDiaUtil(
        DateTime data
    )
    {
        DateTime proximo =
            data.AddDays(1);

        while (
            proximo.DayOfWeek ==
                DayOfWeek.Saturday ||
            proximo.DayOfWeek ==
                DayOfWeek.Sunday
        )
        {
            proximo =
                proximo.AddDays(1);
        }

        return proximo;
    }


    // ==========================================================
    // NOME DO DIA
    // ==========================================================

    static string NomeDiaSemana(
        DateTime data
    )
    {
        switch (data.DayOfWeek)
        {
            case DayOfWeek.Monday:
                return "Segunda";

            case DayOfWeek.Tuesday:
                return "Terça";

            case DayOfWeek.Wednesday:
                return "Quarta";

            case DayOfWeek.Thursday:
                return "Quinta";

            case DayOfWeek.Friday:
                return "Sexta";

            default:
                return "Fim de semana";
        }
    }


    // ==========================================================
    // FORMATA TIME
    // ==========================================================

    static string FormatarTempo(
        TimeSpan tempo
    )
    {
        int horas =
            (int)tempo.TotalHours;

        return $"{horas:D2}:{tempo.Minutes:D2}";
    }


    // ==========================================================
    // FORMATA PONTO
    // ==========================================================

    static string FormatarPonto(
        TimeSpan? ponto
    )
    {
        if (!ponto.HasValue)
        {
            return "NÃO REGISTRADO";
        }

        return ponto.Value.ToString(
            @"hh\:mm"
        );
    }
}