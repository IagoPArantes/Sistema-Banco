package com.example.sistema.de.uma.banco.controller;

import com.example.sistema.de.uma.banco.dto.ContaDto;
import com.example.sistema.de.uma.banco.dto.DepositoDto;
import com.example.sistema.de.uma.banco.entity.Conta;
import com.example.sistema.de.uma.banco.repository.ContaRepository;
import com.example.sistema.de.uma.banco.service.ContaService;
import jakarta.validation.Valid;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

@RequestMapping("conta")
@RestController
public class ContaController {

    @Autowired
    private ContaService contaService;

    @Autowired
    private ContaRepository contaRepository;

    @PostMapping
    public ResponseEntity<ContaDto> save(@Valid @RequestBody ContaDto contaDto) {
        ContaDto conta = contaService.save(contaDto);
        return ResponseEntity.ok(conta);
    }

    @PostMapping("/deposito")
    public ResponseEntity<?> deposito(
            @RequestBody DepositoDto dto
    ) {

        try {

            Conta conta = contaService.depositar(dto);

            return ResponseEntity.ok(conta);

        } catch (Exception e) {

            return ResponseEntity.badRequest()
                    .body(e.getMessage());
        }
    }

    @GetMapping("/saldo/{numeroConta}/{agencia}")
    public ResponseEntity<?> buscarSaldo(
            @PathVariable String numeroConta,
            @PathVariable String agencia
    ) {

        Conta conta =
                contaRepository.findByNumeroContaAndAgencia(
                        numeroConta,
                        agencia
                );

        if (conta == null) {
            return ResponseEntity.badRequest()
                    .body("Conta não encontrada");
        }

        return ResponseEntity.ok(conta.getSaldo());
    }
}
