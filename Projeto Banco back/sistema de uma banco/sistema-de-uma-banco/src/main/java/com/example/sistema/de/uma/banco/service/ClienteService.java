package com.example.sistema.de.uma.banco.service;

import com.example.sistema.de.uma.banco.dto.ClienteDto;
import com.example.sistema.de.uma.banco.dto.ContaDto;
import com.example.sistema.de.uma.banco.entity.Cliente;
import com.example.sistema.de.uma.banco.repository.ClienteRepository;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.stereotype.Service;

@Service
public class ClienteService {

    @Autowired
    private ClienteRepository clienteRepository;

    @Autowired
    private ContaService contaService;

    @Autowired
    private BCryptPasswordEncoder passwordEncoder;

    public ClienteDto save(ClienteDto clienteDto){

        // Converter DTO para entidade
        Cliente cliente = new Cliente();

        cliente.setNome(clienteDto.getNome());
        cliente.setEmail(clienteDto.getEmail());
        cliente.setEndereco(clienteDto.getEndereco());
        cliente.setCpf(clienteDto.getCpf());
        cliente.setTelefone(clienteDto.getTelefone());

        // criptografar senha
        String senhaCriptografada =
                passwordEncoder.encode(clienteDto.getSenha());

        cliente.setSenha(senhaCriptografada);

        // salvar cliente
        Cliente clienteSalvo = clienteRepository.save(cliente);

        // criar conta automática
        ContaDto contaDto = new ContaDto();

        contaDto.setClienteId(clienteSalvo.getId());

        contaService.save(contaDto);

        // retornar DTO
        return new ClienteDto(clienteSalvo);
    }
}