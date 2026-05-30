package com.example.sistema.de.uma.banco.service;

import com.example.sistema.de.uma.banco.dto.ContaDto;
import com.example.sistema.de.uma.banco.dto.DepositoDto;
import com.example.sistema.de.uma.banco.entity.Cliente;
import com.example.sistema.de.uma.banco.entity.Conta;
import com.example.sistema.de.uma.banco.repository.ClienteRepository;
import com.example.sistema.de.uma.banco.repository.ContaRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Random;

@Service
public class ContaService {

    @Autowired
    private ContaRepository contaRepository;

    @Autowired
    private ClienteRepository clienteRepository;

    public ContaDto save(ContaDto contaDto) {

        // Buscar cliente
        Cliente cliente = clienteRepository.findById(contaDto.getClienteId())
                .orElseThrow(() -> new RuntimeException("Cliente não encontrado"));

        // Criar conta
        Conta conta = new Conta();
        conta.setCliente(cliente);


        // Gerar dados automáticos
        conta.setNumeroConta((gerarNumeroConta()));
        conta.setAgencia(gerarAgencia());
        conta.setSaldo(0.0);

        // Salvar
        Conta contaSalva = contaRepository.save(conta);

        // Retornar DTO
        return new ContaDto(
                contaSalva.getNumeroConta(),
                contaSalva.getAgencia(),
                contaSalva.getSaldo(),
                cliente.getId()
        );
    }

    // Gerador de número de agencia
   private String gerarAgencia() {
        return "0001"; //padrão (igual banco real)
   }

    // Gerador de conta
    private String gerarNumeroConta() {
        Random random = new Random();
        int numero = 100000 + random.nextInt(900000);

        return String.valueOf(numero);
    }

    public Conta depositar(DepositoDto dto) {

        Conta conta = contaRepository.findByNumeroConta(dto.getNumeroConta());

        if (conta == null) {
            throw new RuntimeException("Conta não encontrada");
        }

        if (dto.getValor() <= 0) {
            throw new RuntimeException("Valor inválido");
        }

        conta.setSaldo(conta.getSaldo() + dto.getValor());

        return contaRepository.save(conta);
    }
}
