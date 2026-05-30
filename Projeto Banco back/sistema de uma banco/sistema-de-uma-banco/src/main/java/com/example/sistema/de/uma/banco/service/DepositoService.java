package com.example.sistema.de.uma.banco.service;

import com.example.sistema.de.uma.banco.dto.DepositoDto;
import com.example.sistema.de.uma.banco.entity.Conta;
import com.example.sistema.de.uma.banco.repository.ContaRepository;

import jakarta.validation.Valid;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class DepositoService {

    @Autowired
    private ContaRepository contaRepository;

    public Conta depositar(DepositoDto dto) {

        Conta conta =
                contaRepository.findByNumeroConta(dto.getNumeroConta());

        if (conta == null) {
            throw new RuntimeException("Conta não encontrada");
        }

        if (dto.getValor() <= 0) {
            throw new RuntimeException("Valor inválido");
        }

        // soma saldo
        conta.setSaldo(conta.getSaldo() + dto.getValor());

        // salva no banco
        return contaRepository.save(conta);
    }

    public DepositoDto save(@Valid DepositoDto depositoDto) {

        Conta conta = contaRepository
                .findByNumeroConta(depositoDto.getNumeroConta());

        if (conta == null) {
            throw new RuntimeException("Conta não encontrada");
        }

        if (depositoDto.getValor() == null || depositoDto.getValor() <= 0) {
            throw new RuntimeException("Valor inválido");
        }

        // soma o saldo
        conta.setSaldo(conta.getSaldo() + depositoDto.getValor());

        // salva no banco
        contaRepository.save(conta);

        return depositoDto;
    }
}