package com.example.sistema.de.uma.banco.service;

import com.example.sistema.de.uma.banco.dto.SaqueDto;
import com.example.sistema.de.uma.banco.entity.Conta;
import com.example.sistema.de.uma.banco.repository.ContaRepository;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class SaqueService {

    @Autowired
    private ContaRepository contaRepository;

    public void sacar(SaqueDto dto) {

        Conta conta =
                contaRepository.findByNumeroContaAndAgencia(
                        dto.getNumeroConta(),
                        dto.getAgencia()
                );

        if (conta == null) {
            throw new RuntimeException(
                    "Conta não encontrada"
            );
        }

        if (dto.getValor() <= 0) {
            throw new RuntimeException(
                    "Valor inválido"
            );
        }

        if (conta.getSaldo() < dto.getValor()) {
            throw new RuntimeException(
                    "Saldo insuficiente"
            );
        }

        // retirar saldo
        conta.setSaldo(
                conta.getSaldo() - dto.getValor()
        );

        // salvar
        contaRepository.save(conta);
    }
}